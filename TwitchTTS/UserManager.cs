using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;

namespace TwitchTTS
{
    internal class UserManager
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
        private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "users.json");

        public ObservableCollection<User> Users { get; } = [];

        public UserManager()
        {
            Load();
        }

        public User GetUserInfo(string username)
        {
            User? userEntry = Users.Where(u => u.Username == username).FirstOrDefault();
            if (userEntry != null)
            {
                return userEntry;
            }

            User user = new()
            {
                Username = username,
                VoiceId = Random.Shared.Next(0, 54),
                IsMuted = false
            };
            Users.Add(user);
            Save();
            return user;
        }

        public void Load()
        {
            Users.Clear();
            if (!File.Exists(_filePath)) 
                return;
            var loaded = JsonSerializer.Deserialize<List<User>>(File.ReadAllText(_filePath)) ?? [];
            foreach (var u in loaded) 
                Users.Add(u);
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(Users, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }

        public void UpdateUser(User user)
        {
            User oldEntry = Users.First(u => u.Username == user.Username);
            oldEntry.IsMuted = user.IsMuted;
            oldEntry.VoiceId = user.VoiceId;
            Save();
        }
    }
}
