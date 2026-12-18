using Microsoft.VisualBasic;
using NAudio.Wave;
using SherpaOnnx;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TwitchTTS
{
    internal class MessageAudioPlayer
    {
        private OfflineTts? _tts = null;
        //private PiperTts? _tts = null;
        private readonly object _mutex = new();
        private Thread _workerThread;
        private QueuedMessage? _messageToPlay = null;
        WaveOutEvent? _output = null;
        public MessageAudioPlayer()
        {

            string modelDir = System.IO.Path.Combine(AppContext.BaseDirectory, "kokoro-multi-lang-v1_0");
            var config = new OfflineTtsConfig();
            config.Model.Kokoro.Model = Path.Combine(modelDir, "model.onnx");
            config.Model.Kokoro.Voices = Path.Combine(modelDir, "voices.bin");
            config.Model.Kokoro.Tokens = Path.Combine(modelDir, "tokens.txt");
            config.Model.Kokoro.Lang = "en-us";
            config.Model.Kokoro.DataDir = Path.Combine(modelDir, "espeak-ng-data");
            config.Model.Kokoro.Lexicon = Path.Combine(modelDir, "lexicon-us-en.txt");
            config.Model.NumThreads = Math.Max(1, Environment.ProcessorCount / 2);
            config.Model.Provider = "cpu";
            //config.Model.Debug = 1; //You can only see debug output when the project has a cmd prompt console. Change <OutputType>WinExe</OutputType> to <OutputType>Exe</OutputType> in TwitchTTS.csproj

            _tts = new OfflineTts(config);

            _workerThread = new Thread(WorkerThreadFnc)
            {
                IsBackground = true,
                Name = "TTS worker"
            };
            _workerThread.Start();
        }

        public bool IsMessagePlaying()
        {
            lock(_mutex)
            {
                return (_messageToPlay != null);
            }
        }

        public void PlayMessage(QueuedMessage message)
        {
            lock (_mutex)
            {
                _messageToPlay = message;
            }
        }

        public void StopCurrentMessage()
        {
            lock (_mutex)
            {
                if (_output == null) //No message to stop?
                {
                    return;
                }
                _output.Stop();
                _output = null;
            }
        }

        public void Speak(QueuedMessage message, float speed = 1.0f)
        {
            if (string.IsNullOrWhiteSpace(message.Text))
                return;

            var audio = _tts.Generate(message.Text, speed, message.VoiceId);
            float[] samples = audio.Samples;

            if (samples == null || samples.Length == 0 || audio.SampleRate <= 0)
            {
                //System.Diagnostics.Debug.WriteLine($"TTS produced no audio for: \"{message.Text}\"");
                return;
            }

            var bytes = new byte[samples.Length * sizeof(short)];
            for (int i = 0; i < samples.Length; i++)
            {
                short s = (short)(Math.Clamp(samples[i], -1f, 1f) * short.MaxValue);
                BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i * 2), s); // using System.Buffers.Binary;
            }

            var format = new WaveFormat(audio.SampleRate, 16, 1);
            using var stream = new RawSourceWaveStream(new MemoryStream(bytes), format);
            lock(_mutex)
            {
                _output = new WaveOutEvent();
                _output.Init(stream);
                _output.Play();
            }

            while (true)
            {
                lock(_mutex)
                {
                    if (_output == null) //Stopped early?
                    {
                        return;
                    }
                    if (_output.PlaybackState != PlaybackState.Playing)
                    {
                        _output = null;
                        return;
                    }
                }
                Thread.Sleep(50);
            }
        }
        
        private void WorkerThreadFnc()
        {
            while (true)
            {
                Thread.Sleep(100); //Reduce cpu usage

                lock (_mutex)
                {
                    if (_messageToPlay == null)
                    {
                        continue;
                    }
                }
                Speak(_messageToPlay);
                lock (_mutex)
                {
                    _messageToPlay = null;
                }
            }
        }

    }
}
