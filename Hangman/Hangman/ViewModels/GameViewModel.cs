using Hangman.Commands;
using Hangman.Models;
using Hangman.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private readonly UserService _userService;
        private readonly GameSessionService _sessionService;
        private readonly GamePersistenceService _gamePersistenceService;
        private readonly Dictionary<char, LetterItem> _alphabetIndex = new();

        private string _categoryName;
        private int _timerDisplay;
        private GameStatusViewModel _statusOverlay;

        public Action OpenGameRequested { get; set; }
        public Action StatisticsRequested { get; set; }
        public Action ExitRequested { get; set; }

        public User CurrentUser { get; }
        public GameLogic Game => _sessionService.CurrentGame;
        public ObservableCollection<LetterItem> Alphabet { get; } = new();

        public string CategoryName
        {
            get => _categoryName;
            set => SetProperty(ref _categoryName, value);
        }

        public int TimerDisplay
        {
            get => _timerDisplay;
            set => SetProperty(ref _timerDisplay, value);
        }

        public GameStatusViewModel StatusOverlay
        {
            get => _statusOverlay;
            set => SetProperty(ref _statusOverlay, value);
        }

        public string HangmanImagePath => $"/Resources/Images/Hangman/stage{Game.Mistakes}.png";

        public bool[] HeartsState => Enumerable.Range(0, Game.MaxMistakes)
                                               .Select(i => i < (Game.MaxMistakes - Game.Mistakes))
                                               .ToArray();

        public GameViewModel(User user, string category, UserService userService, WordService wordService, GamePersistenceService gamePersistenceService, GameState? savedState = null)
        {
            CurrentUser = user;
            CategoryName = category;
            _userService = userService;
            _gamePersistenceService = gamePersistenceService;

            _sessionService = new GameSessionService(wordService);
            _sessionService.TimerTicked = (time) => TimerDisplay = time;
            _sessionService.TimeExpired = HandleGameOver;
            _sessionService.GameOver = HandleGameOver;
            _sessionService.LevelWon = HandleLevelWon;
            _sessionService.GameWonCompletely = HandleVictory;

            GuessLetterCommand = new RelayCommand(ExecuteGuess);
            NewGameCommand = new RelayCommand(ExecuteNewGame);
            OpenGameCommand = new RelayCommand(ExecuteOpenGame);
            SaveGameCommand = new RelayCommand(ExecuteSave);
            StatisticsCommand = new RelayCommand(ExecuteStatistics);
            CancelCommand = new RelayCommand(ExecuteCancel);
            SelectCategoryCommand = new RelayCommand(ExecuteSelectCategory);
            AboutCommand = new RelayCommand(ExecuteAbout);
            RestartCommand = new RelayCommand(ExecuteRestart);
            HandleKeyPressCommand = new RelayCommand(ExecuteKeyPress);

            InitializeAlphabet();

            if (savedState != null) 
                LoadSavedGame(savedState);
            else 
                InitializeRound(category);
        }

        public ICommand GuessLetterCommand { get; }
        public ICommand NewGameCommand { get; }
        public ICommand OpenGameCommand { get; }
        public ICommand SaveGameCommand { get; }
        public ICommand StatisticsCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand SelectCategoryCommand { get; }
        public ICommand AboutCommand { get; }
        public ICommand RestartCommand { get; }
        public ICommand HandleKeyPressCommand { get; }


        private void InitializeAlphabet()
        {
            Alphabet.Clear();
            _alphabetIndex.Clear();
            foreach (char c in "ABCDEFGHIJKLMNOPQRSTUVWXYZ")
            {
                var item = new LetterItem(c);
                Alphabet.Add(item);
                _alphabetIndex[c] = item;
            }
        }

        private void InitializeRound(string category)
        {
            StatusOverlay = null;
            _sessionService.StartNewSession(category);
            ResetAlphabetUI();
            RefreshGameUI();
        }

        private void ExecuteGuess(object parameter)
        {
            if (StatusOverlay != null) 
                return;

            char letter = parameter switch
            {
                LetterItem item => item.Character,
                string s when s.Length > 0 => s[0],
                _ => '\0'
            };

            if (letter != '\0' && _alphabetIndex.TryGetValue(char.ToUpper(letter), out var letterItem))
            {
                if (!letterItem.IsEnabled) 
                    return;

                letterItem.IsEnabled = false;
                _sessionService.ProcessGuess(letterItem.Character);
                RefreshGameUI();
            }
        }

        private void HandleLevelWon()
        {
            _sessionService.StartNextLevel();
            ResetAlphabetUI();
            RefreshGameUI();
        }

        private void HandleGameOver()
        {
            UpdateEndGameStats(false);
            StatusOverlay = new GameStatusViewModel(
                "GAME OVER", $"The word was {Game.TargetWord}", "Try again!",
                "/Resources/Images/dead_stickman.png", "/Resources/Images/skull.png",
                "Try again", RestartCommand);
        }

        private void HandleVictory()
        {
            UpdateEndGameStats(true);
            StatusOverlay = new GameStatusViewModel(
                "VICTORY!", "Great job!", $"Time left: {TimerDisplay}s",
                "/Resources/Images/medal.png", "/Resources/Images/trophy.png",
                "AWESOME", RestartCommand);
        }

        private void UpdateEndGameStats(bool won)
        {
            _sessionService.StopSession();
            CurrentUser.UpdateStatistics(CategoryName, won);
            _userService.SaveAll();
        }

        private void ExecuteSave(object parameter)
        {
            var state = new GameState
            {
                Username = CurrentUser.Name,
                TargetWord = Game.TargetWord,
                Category = CategoryName,
                Mistakes = Game.Mistakes,
                CurrentLevel = Game.CurrentLevel,
                RemainingTime = _sessionService.RemainingTime,
                GuessedLetters = Game.GuessedLetters.ToList(),
                SaveDate = DateTime.Now
            };
            _gamePersistenceService.SaveGame(state);
        }

        private void ExecuteKeyPress(object parameter)
        {
            if (parameter is not KeyEventArgs e) 
                return;

            if (StatusOverlay != null)
            {
                if (e.Key == Key.Enter) 
                    ExecuteRestart(null);
                return;
            }

            string keyStr = e.Key.ToString();
            if (keyStr.Length == 1 && char.IsLetter(keyStr[0]))
            {
                ExecuteGuess(keyStr);
            }
        }

        private void RefreshGameUI()
        {
            OnPropertyChanged(nameof(Game));
            OnPropertyChanged(nameof(HangmanImagePath));
            OnPropertyChanged(nameof(HeartsState));
        }

        private void ResetAlphabetUI()
        {
            foreach (var item in Alphabet)
                item.IsEnabled = true;
        }

        private void ExecuteNewGame(object parameter) => InitializeRound(CategoryName);
        private void ExecuteRestart(object parameter) => InitializeRound(CategoryName);
        private void ExecuteOpenGame(object parameter) { _sessionService.StopSession(); OpenGameRequested?.Invoke(); }
        private void ExecuteStatistics(object parameter) { _sessionService.StopSession(); StatisticsRequested?.Invoke(); }
        private void ExecuteCancel(object parameter) { _sessionService.StopSession(); ExitRequested?.Invoke(); }

        private void ExecuteSelectCategory(object parameter)
        {
            if (parameter is string newCat)
            {
                CategoryName = newCat;
                InitializeRound(newCat);
            }
        }
        private void ExecuteAbout(object parameter)
        {
            System.Windows.MessageBox.Show("Student: Stoica Anna Maria\nSpecializare: Informatică", "About");
        }

        private void LoadSavedGame(GameState state)
        {
            _sessionService.LoadExistingSession(state);
            foreach (var letter in state.GuessedLetters)
                if (_alphabetIndex.TryGetValue(char.ToUpper(letter), out var item)) 
                    item.IsEnabled = false;

            RefreshGameUI();
        }
    }
}
