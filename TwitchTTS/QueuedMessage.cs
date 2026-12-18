using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace TwitchTTS
{
    internal class QueuedMessage : INotifyPropertyChanged
    {
        private bool _isPlaying = false;

        public event PropertyChangedEventHandler? PropertyChanged;
        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                if (_isPlaying == value) return;
                _isPlaying = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPlaying)));
            }
        }
        public string Username { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public int VoiceId { get; set; } = 0;
        public int MessageId { get; set; } = 0;
    }
}
