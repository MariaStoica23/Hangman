using System.IO;
using System.Text;
using System.Text.Json;

namespace Hangman.Services
{
    public class WordService
    {
        public const string AllCategoriesLabel = "All Categories";
        private readonly string _dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Data", "Words");
        private readonly Random _random = new Random();
        private readonly Dictionary<string, List<string>> _cachedCategories = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        public List<string> GetAvailableCategories()
        {
            if (!Directory.Exists(_dataFolder)) 
                return new List<string>();

            return Directory.GetFiles(_dataFolder, "*.json")
                            .Select(f => Path.GetFileNameWithoutExtension(f))
                            .ToList();
        }

        public string GetRandomWord(string category)
        {
            var words = GetWordsForCategory(category);
            if (words == null || !words.Any()) 
                return "HANGMAN";

            return words[_random.Next(words.Count)].ToUpper();
        }

        private List<string> GetWordsForCategory(string category)
        {
            if (_cachedCategories.TryGetValue(category, out var cachedWords))
                return cachedWords;

            List<string> wordsToCache = new List<string>();

            if (category.Equals(AllCategoriesLabel, StringComparison.OrdinalIgnoreCase) || category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var cat in GetAvailableCategories())
                {
                    wordsToCache.AddRange(LoadWordsFromFile(cat));
                }
            }
            else
            {
                wordsToCache = LoadWordsFromFile(category);
            }

            if (wordsToCache.Any())
                _cachedCategories[category] = wordsToCache;

            return wordsToCache;
        }
        private List<string> LoadWordsFromFile(string categoryName)
        {
            string filePath = Path.Combine(_dataFolder, $"{categoryName}.json");
            if (!File.Exists(filePath)) 
                return new List<string>();

            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<List<string>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<string>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading words for {categoryName}: {ex.Message}");
                return new List<string>();
            }
        }
    }
}
