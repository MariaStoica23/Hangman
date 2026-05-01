using Hangman.Models;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace Hangman.Services
{
    public class UserService
    {
        private readonly string _filePath;

        private List<User> _cachedUsers;

        public UserService()
        {
            _filePath = InitializeStorage();
        }

        private string InitializeStorage()
        {
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HangmanGame");

            if (!Directory.Exists(folderPath)) 
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "users.json");
            if (!File.Exists(filePath))
            {
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Data", "users.json");
                if (File.Exists(templatePath)) 
                    File.Copy(templatePath, filePath);
                else 
                    File.WriteAllText(filePath, "[]");
            }
            return filePath;
        }

        public List<User> LoadUsers()
        {
            if (_cachedUsers != null) 
                return _cachedUsers;

            try
            {
                string jsonString = File.ReadAllText(_filePath);
                _cachedUsers = JsonSerializer.Deserialize<List<User>>(jsonString) ?? new List<User>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading users: {ex.Message}");
                _cachedUsers = new List<User>();
            }

            return _cachedUsers;
        }

        public void SaveAll()
        {
            if (_cachedUsers == null) 
                return;

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_cachedUsers, options);
            File.WriteAllText(_filePath, json);
        }

        public void AddUser(User user)
        {
            var users = LoadUsers();
            if (!users.Any(u => u.Name.Equals(user.Name, StringComparison.OrdinalIgnoreCase)))
            {
                users.Add(user);
                SaveAll();
            }
        }

        public void DeleteUser(string username)
        {
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Name.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user != null)
            {
                users.Remove(user);
                SaveAll();
            }
        }
    }
}
