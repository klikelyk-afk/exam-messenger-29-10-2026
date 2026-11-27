using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace exam_messenger_29_10_2026
{
    public class UserProfileData
    {
        public string Username { get; set; } = "";
        public List<ContactItem> Contacts { get; set; } = new List<ContactItem>();
        public List<string> IncomingRequests { get; set; } = new List<string>();
        public List<GroupChatInfo> Groups { get; set; } = new List<GroupChatInfo>();
        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }

    public static class LocalStorage
    {
        private static readonly string BaseFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "exam_messenger_29_10_2026");

        private static readonly string UsersFile = Path.Combine(BaseFolder, "users.json");

        static LocalStorage()
        {
            Directory.CreateDirectory(BaseFolder);
        }

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static List<UserAccount> LoadUsers()
        {
            if (!File.Exists(UsersFile)) return new List<UserAccount>();
            string json = File.ReadAllText(UsersFile);
            return JsonSerializer.Deserialize<List<UserAccount>>(json) ?? new List<UserAccount>();
        }

        public static void SaveUsers(List<UserAccount> users)
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(UsersFile, json);
        }

        public static string GetProfilePath(string username)
        {
            string safeName = string.Join("_", username.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(BaseFolder, $"profile_{safeName}.json");
        }

        public static UserProfileData LoadProfile(string username)
        {
            string path = GetProfilePath(username);
            if (!File.Exists(path))
            {
                return new UserProfileData { Username = username };
            }
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<UserProfileData>(json) ?? new UserProfileData { Username = username };
        }

        public static void SaveProfile(UserProfileData profile)
        {
            string path = GetProfilePath(profile.Username);
            string json = JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}