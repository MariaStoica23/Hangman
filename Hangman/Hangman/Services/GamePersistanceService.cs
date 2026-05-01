using Hangman.Models;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace Hangman.Services
{
    public class GamePersistenceService
    {
        private readonly string _saveFolder;
        private readonly JsonSerializerOptions _jsonOptions;

        public GamePersistenceService()
        {
            _saveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HangmanGame", "Saves");

            if (!Directory.Exists(_saveFolder))
                Directory.CreateDirectory(_saveFolder);

            _jsonOptions = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
        }

        private string GetFilePathForUser(string username)
        {
            return Path.Combine(_saveFolder, $"{username}_saves.json");
        }

        public List<GameState> GetSavesForUser(string username)
        {
            string filePath = GetFilePathForUser(username);
            if (!File.Exists(filePath)) 
                return new List<GameState>();

            try
            {
                string jsonString = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<GameState>>(jsonString, _jsonOptions) ?? new List<GameState>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error reading saves: {ex.Message}");
                return new List<GameState>();
            }
        }

        public void SaveGame(GameState newState)
        {
            var userSaves = GetSavesForUser(newState.Username);
            var existing = userSaves.FirstOrDefault(s => s.SaveId == newState.SaveId);

            if (existing != null)
            {
                int index = userSaves.IndexOf(existing);
                userSaves[index] = newState;
            }
            else
            {
                userSaves.Add(newState);
            }

            File.WriteAllText(GetFilePathForUser(newState.Username), JsonSerializer.Serialize(userSaves, _jsonOptions));
        }

        public void DeleteSaveById(string username, Guid saveId)
        {
            var userSaves = GetSavesForUser(username);
            if (userSaves.RemoveAll(s => s.SaveId == saveId) > 0)
            {
                File.WriteAllText(GetFilePathForUser(username), JsonSerializer.Serialize(userSaves, _jsonOptions));
            }
        }

        public void DeleteAllSavesForUser(string username)
        {
            string filePath = GetFilePathForUser(username);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
