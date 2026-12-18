using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace TwitchTTS
{
    internal class User : INotifyPropertyChanged
    {
        bool _isMuted = false;
        int _voiceId = 11;

        public event PropertyChangedEventHandler? PropertyChanged;
        
        public string Username { get; set; }
        public bool IsMuted
        {
            get => _isMuted;
            set
            {
                if (_isMuted == value) return;
                _isMuted = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsMuted)));
            }
        }
        public int VoiceId
        {
            get => _voiceId;
            set
            {
                if (_voiceId == value) return;
                _voiceId = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VoiceId)));
            }
        }
    }
}
