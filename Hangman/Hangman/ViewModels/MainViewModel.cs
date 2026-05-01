using Hangman.Models;
using Hangman.Services;
using System.Windows;

namespace Hangman.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly UserService _userService;
        private readonly WordService _wordService;
        private readonly GamePersistenceService _gamePersistenceService;

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        private BaseViewModel _currentViewModel;
        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        public MainViewModel()
        {
            _userService = new UserService();
            _wordService = new WordService();
            _gamePersistenceService = new GamePersistenceService();

            SwitchToStart();
        }

        public void SwitchToStart()
        {
            CurrentViewModel = new StartViewModel
            {
                PlayRequested = SwitchToHome,
                ExitRequested = () => Application.Current.Shutdown()
            };
        }

        public void SwitchToHome()
        {
            CurrentViewModel = new HomeViewModel(_userService, _gamePersistenceService)
            {
                NewPlayerRequested = SwitchToNewPlayer,
                PlayRequested = SwitchToCategorySelection,
                ExitRequested = () => Application.Current.Shutdown(),
                UserSelected = (user) => { SelectedUser = user; }
            };
        }

        public void SwitchToNewPlayer()
        {
            CurrentViewModel = new NewPlayerViewModel(_userService)
            {
                CloseRequested = SwitchToHome
            };
        }

        public void SwitchToCategorySelection()
        {
            CurrentViewModel = new CategorySelectionViewModel
            {
                BackRequested = SwitchToHome,
                CategorySelected = (category) => SwitchToGame(category)
            };
        }

        public void SwitchToGame(string category, GameState? savedState = null)
        {
            if (SelectedUser == null)
            {
                SwitchToHome();
                return;
            }

            CurrentViewModel = new GameViewModel(SelectedUser, category, _userService, _wordService, _gamePersistenceService, savedState)
            {
                ExitRequested = SwitchToHome,
                OpenGameRequested = SwitchToResumeGame,
                StatisticsRequested = SwitchToStatistics
            };
        }

        public void SwitchToResumeGame()
        {
            if (SelectedUser == null) 
                return;

            CurrentViewModel = new ResumeGameViewModel(SelectedUser, _gamePersistenceService)
            {
                GameSelected = (savedState) =>
                {
                    _gamePersistenceService.DeleteSaveById(SelectedUser.Name, savedState.SaveId);
                    SwitchToGame(savedState.Category, savedState);
                },
                CancelRequested = SwitchToHome
            };
        }

        public void SwitchToStatistics()
        {
            CurrentViewModel = new StatisticsViewModel(_userService)
            {
                BackRequested = SwitchToHome,
            };
        }
    }
}
