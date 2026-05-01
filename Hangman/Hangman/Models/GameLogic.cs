namespace Hangman.Models
{
    public class GameLogic
    {
        public string TargetWord { get; }
        public int MaxMistakes { get; } = 6;
        public HashSet<char> GuessedLetters { get; private set; }
        public int Mistakes { get; private set; }
        public int CurrentLevel { get; private set; }

        public string MaskedWord => GetMaskedWord();
        public bool IsWon => TargetWord.All(c => GuessedLetters.Contains(c));
        public bool IsLost => (Mistakes >= MaxMistakes);


        public GameLogic(string word, int level = 1)
            : this(word.ToUpper(), level, 0, new List<char>())
        {
        }

        public GameLogic(string word, int level, int mistakes, IEnumerable<char> guessedLetters)
        {
            TargetWord = word.ToUpper();
            CurrentLevel = level;
            Mistakes = mistakes;
            GuessedLetters = new HashSet<char>(guessedLetters.Select(char.ToUpper));
        }


        public bool GuessLetter(char letter)
        {
            letter = char.ToUpper(letter);
            if (GuessedLetters.Contains(letter)) 
                return false;

            GuessedLetters.Add(letter);

            if (!TargetWord.Contains(letter))
            {
                Mistakes++;
                return false;
            }
            return true;
        }

        private string GetMaskedWord()
        {
            char[] display = new char[TargetWord.Length];
            for (int i = 0; i < TargetWord.Length; i++)
            {
                char c = TargetWord[i];
                display[i] = GuessedLetters.Contains(c) ? c : ' ';
            }
            return new string(display);
        }
    }
}
