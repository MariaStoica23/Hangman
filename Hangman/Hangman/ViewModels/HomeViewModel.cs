using Hangman.Commands;
using Hangman.Models;
using Hangman.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly UserService _userService;
        private readonly GamePersistenceService _gamePersistenceService;
        private User _selectedUser;

        public ObservableCollection<User> Users { get; }

        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (SetProperty(ref _selectedUser, value))
                {
                    UserSelected?.Invoke(value);
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public Action<User> UserSelected { get; set; }
        public Action NewPlayerRequested { get; set; }
        public Action PlayRequested { get; set; }
        public Action ExitRequested { get; set; }


        public HomeViewModel(UserService userService, GamePersistenceService gamePersistenceService)
        {
            _userService = userService;
            _gamePersistenceService = gamePersistenceService;

            Users = new ObservableCollection<User>(_userService.LoadUsers());

            PlayCommand = new RelayCommand(ExecutePlay, _ => SelectedUser != null);
            DeletePlayerCommand = new RelayCommand(ExecuteDelete, _ => SelectedUser != null);
            NewPlayerCommand = new RelayCommand(ExecuteNewPlayer);
            ExitCommand = new RelayCommand(ExecuteExit);
        }

        public ICommand PlayCommand { get; }
        public ICommand DeletePlayerCommand { get; }
        public ICommand NewPlayerCommand { get; }
        public ICommand ExitCommand { get; }

        private void ExecutePlay(object parameter)
        {
            PlayRequested?.Invoke();
        }

        private void ExecuteDelete(object parameter)
        {
            if (SelectedUser == null) 
                return;

            _gamePersistenceService.DeleteAllSavesForUser(SelectedUser.Name);
            _userService.DeleteUser(SelectedUser.Name);

            Users.Remove(SelectedUser);
            SelectedUser = null;
        }

        private void ExecuteNewPlayer(object parameter)
        {
            NewPlayerRequested?.Invoke();
        }

        private void ExecuteExit(object parameter)
        {
            ExitRequested?.Invoke();
        }
    }
}
