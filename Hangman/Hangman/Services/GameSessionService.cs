using Hangman.Models;
using System.Windows.Threading;

namespace Hangman.Services
{
    public class GameSessionService
    {
        private const int MaxSecondsPerRound = 30;
        private const int WinsRequiredToWinGame = 3;

        private readonly WordService _wordService;
        private readonly DispatcherTimer _timer;
        private int _remainingTime;

        public Action<int> TimerTicked { get; set; }
        public Action TimeExpired { get; set; }
        public Action GameOver { get; set; }
        public Action LevelWon { get; set; }
        public Action GameWonCompletely { get; set; }

        public int RemainingTime => _remainingTime;
        public GameLogic CurrentGame { get; private set; }
        public int ConsecutiveWins { get; private set; } = 0;
        public string SelectedCategory { get; private set; }


        public GameSessionService(WordService wordService)
        {
            _wordService = wordService;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;
        }


        public void StartNewSession(string category)
        {
            SelectedCategory = category;
            ConsecutiveWins = 0;
            StartNextLevel();
        }

        public void StartNextLevel()
        {
            string word = _wordService.GetRandomWord(SelectedCategory);
            CurrentGame = new GameLogic(word, ConsecutiveWins + 1);

            ResetTimer();
        }

        public void LoadExistingSession(GameState state)
        {
            _timer.Stop();
            SelectedCategory = state.Category;
            ConsecutiveWins = state.CurrentLevel - 1;

            CurrentGame = new GameLogic(state.TargetWord, state.CurrentLevel, state.Mistakes, state.GuessedLetters);
            _remainingTime = state.RemainingTime;

            TimerTicked?.Invoke(_remainingTime);
            _timer.Start();
        }

        public bool ProcessGuess(char letter)
        {
            bool isCorrect = CurrentGame.GuessLetter(letter);

            if (CurrentGame.IsWon)
            {
                _timer.Stop();
                ConsecutiveWins++;

                if (ConsecutiveWins >= WinsRequiredToWinGame)
                    GameWonCompletely?.Invoke();
                else
                    LevelWon?.Invoke();
            }
            else if (CurrentGame.IsLost)
            {
                HandleLoss();
            }

            return isCorrect;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _remainingTime--;
            TimerTicked?.Invoke(_remainingTime);

            if (_remainingTime <= 0)
            {
                HandleLoss();
                TimeExpired?.Invoke();
            }
        }

        private void HandleLoss()
        {
            _timer.Stop();
            ConsecutiveWins = 0;
            GameOver?.Invoke();
        }

        public void ResetTimer()
        {
            _timer.Stop();
            _remainingTime = MaxSecondsPerRound;
            TimerTicked?.Invoke(_remainingTime);
            _timer.Start();
        }

        public void StopSession() => _timer.Stop();
    }
}
