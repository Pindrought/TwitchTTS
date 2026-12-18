using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using TwitchLib.Client;
using TwitchLib.Client.Events;
using TwitchLib.Client.Models;
using TwitchLib.Communication.Clients;
using TwitchLib.Communication.Models;

namespace TwitchTTS
{
    internal class TwitchMessageHandler
    {
        private TwitchClient? _client = null;
        public event Action<string, string>? OnMessageReceivedCallback = null;

        public TwitchMessageHandler()
        {
            if (!TwitchCredentialManager.Initialize())
            {
                Environment.Exit(-1);
            }

            ConnectionCredentials credentials = new ConnectionCredentials(TwitchCredentialManager.UserId, TwitchCredentialManager.AuthToken);
            var clientOptions = new ClientOptions
            {
                MessagesAllowedInPeriod = 750,
                ThrottlingPeriod = TimeSpan.FromSeconds(30)
            };

            WebSocketClient customClient = new WebSocketClient(clientOptions);
            _client = new TwitchClient(customClient);
            _client.Initialize(credentials, TwitchCredentialManager.ChannelName);

            _client.AddChatCommandIdentifier('!');
            _client.OnMessageReceived += OnMessageReceived;
            _client.OnChatCommandReceived += OnChatCommandReceived;

            if (!_client.Connect())
            {
                MessageBox.Show("Failed to connect to twitch! Fix your connection credentials in your config.ini. You can still test out the text to speech features with the provided textbox/button.");
            }
        }

        private void OnChatCommandReceived(object? sender, OnChatCommandReceivedArgs e)
        {
            var args = e.Command.ArgumentsAsList;
            var user = e.Command.ChatMessage.DisplayName;
            var cmd = e.Command.CommandText.ToLower();
            var msg = e.Command.ChatMessage.Message;

            switch (cmd)
            {
                case "help":
                    _client.SendMessage(TwitchCredentialManager.ChannelName, $"@{user} Example response to !help.");
                    break;
            }

        }

        private void OnMessageReceived(object? sender, OnMessageReceivedArgs e)
        {
            string user = e.ChatMessage.DisplayName;
            var msg = e.ChatMessage.Message;
            if (msg.StartsWith("!") == false) //Make sure we are ignoring commands - all of our commands start with an exclamation mark - !
            {
                string cleanedText = Regex.Replace(msg, @"http[^\s]+", ""); //no url aids spam - this should remove url's from the string
                if (OnMessageReceivedCallback != null)
                {
                    OnMessageReceivedCallback(user, cleanedText);
                }
            }
        }

    }
}
