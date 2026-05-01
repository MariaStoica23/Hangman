namespace Hangman.Models
{
    public class GameState
    {
        public Guid SaveId { get; set; } = Guid.NewGuid();
        public string Username { get; set; }
        public string TargetWord { get; set; }
        public string Category { get; set; }
        public int Mistakes { get; set; }
        public int CurrentLevel { get; set; }
        public int RemainingTime { get; set; }
        public List<char> GuessedLetters { get; set; }
        public DateTime SaveDate { get; set; }
        public string MaskedWordDisplay
        {
            get => DisplayMaskedWord();
        }

        private string DisplayMaskedWord()
        {
            if (string.IsNullOrEmpty(TargetWord)) 
                return string.Empty;
            if (GuessedLetters == null) 
                return new string('_', TargetWord.Length);

            var guessedSet = new HashSet<char>(GuessedLetters.Select(char.ToUpper));
            var display = TargetWord.Select(c => guessedSet.Contains(char.ToUpper(c)) ? c : '_');

            return string.Join(" ", display);
        }
    }
}
