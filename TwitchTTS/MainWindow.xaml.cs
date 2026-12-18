using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace TwitchTTS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TwitchMessageHandler _messageHandler = new();
        MessageAudioPlayer _messageAudioPlayer = new();
        ObservableCollection<QueuedMessage> _queuedMessages = [];
        QueuedMessage? _messageBeingPlayed = null;
        int messageId = 0;
        readonly DispatcherTimer _uiTimer = new();

        UserManager _userManager = new();

        public MainWindow()
        {
            InitializeComponent();
            MessagesGrid.ItemsSource = _queuedMessages;
            UsersGrid.ItemsSource = _userManager.Users;

            _userManager.Load();

            _uiTimer.Interval = TimeSpan.FromMilliseconds(100);
            _uiTimer.Tick += OnUiTimerTick;
            _uiTimer.Start();

            _messageHandler.OnMessageReceivedCallback += OnMessage;

        }

        private void OnUiTimerTick(object? sender, EventArgs e)
        {
            if (_messageBeingPlayed != null)
            {
                if (_messageAudioPlayer.IsMessagePlaying())
                {
                    return;
                }
                _queuedMessages.Remove(_messageBeingPlayed);
                _messageBeingPlayed = null;
            }

            if (_queuedMessages.Count > 0)
            {
                _messageBeingPlayed = _queuedMessages[0];
                _messageBeingPlayed.IsPlaying = true;
                _messageAudioPlayer.PlayMessage(_messageBeingPlayed);
            }
        }

        private void OnMessage(string user, string message)
        {
            messageId += 1;
            User userInfo = _userManager.GetUserInfo(user);
            if (userInfo.IsMuted)
            {
                return;
            }

            QueuedMessage queuedMessage = new()
            {
                MessageId = messageId,
                Username = user,
                Text = message,
                VoiceId = userInfo.VoiceId,
                IsPlaying = false
            };
            Dispatcher.Invoke(() =>
            {
                _queuedMessages.Add(queuedMessage);
                UsersGrid.Items.Refresh();
            }
            );
            //using var tts = new PiperTts(System.IO.Path.Combine(
            //                            AppContext.BaseDirectory,
            //                            "Models",
            //                            "en_US-amy-low",
            //                            "en_US-amy-low.onnx"));

            //await tts.SpeakAsync(message);
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Finished.");
        }

        private void RemoveMessage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: QueuedMessage message })
            {
                _queuedMessages.Remove(message);

                if (message.IsPlaying)
                {
                    _messageAudioPlayer.StopCurrentMessage();
                }
            }
        }

        private void ToggleMute_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: User user })
            {
                for (int i = _queuedMessages.Count - 1; i >= 0; i--)
                {
                    if (_queuedMessages[i].Username == user.Username)
                    {
                        _queuedMessages.RemoveAt(i);
                    }
                }

                if (_messageBeingPlayed != null)
                {

                    if (_messageBeingPlayed.Username == user.Username)
                    {
                        _messageAudioPlayer.StopCurrentMessage();
                    }
                }

                user.IsMuted = !user.IsMuted;

                _userManager.UpdateUser(user);

            }
        }

        private void TogglePrevVoice_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: User user })
            {
                int voiceId = user.VoiceId;
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    voiceId -= 10;
                }
                else
                {
                    voiceId -= 1;
                }
                if (voiceId <0)
                {
                    voiceId = 0;
                }

                user.VoiceId = voiceId;
                _userManager.UpdateUser(user);
            }
        }

        private void ToggleNextVoice_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: User user })
            {
                int voiceId = user.VoiceId;
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    voiceId += 10;
                }
                else
                {
                    voiceId += 1;
                }
                if (voiceId >53)
                {
                    voiceId = 53;
                }

                user.VoiceId = voiceId;
                _userManager.UpdateUser(user);
            }
        }
    }
}