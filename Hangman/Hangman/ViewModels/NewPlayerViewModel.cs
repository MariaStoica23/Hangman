using Hangman.Commands;
using Hangman.Models;
using Hangman.Services;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class NewPlayerViewModel : BaseViewModel
    {
        private const int TotalAvatars = 12;
        private readonly UserService _userService;
        private readonly List<string> _avatars;
        private string _playerName;
        private int _currentAvatarIndex = 0;

        public Action CloseRequested { get; set; }

        public string PlayerName
        {
            get => _playerName;
            set
            {
                if (SetProperty(ref _playerName, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string CurrentAvatarPath => _avatars[_currentAvatarIndex];

        public NewPlayerViewModel(UserService userService)
        {
            _userService = userService;
            _avatars = InitializeAvatars();

            NextAvatarCommand = new RelayCommand(ExecuteNextAvatar);
            PreviousAvatarCommand = new RelayCommand(ExecutePreviousAvatar);
            CreateCommand = new RelayCommand(ExecuteCreate, CanCreate);
            CancelCommand = new RelayCommand(ExecuteCancel);
        }

        public ICommand NextAvatarCommand { get; }
        public ICommand PreviousAvatarCommand { get; }
        public ICommand CreateCommand { get; }
        public ICommand CancelCommand { get; }

        private List<string> InitializeAvatars()
        {
            var list = new List<string>();
            for (int i = 1; i <= TotalAvatars; i++)
            {
                string avatarFileName = $"avatar{i:D2}.png";
                list.Add($"/Resources/Images/Avatars/{avatarFileName}");
            }
            return list;
        }

        private void ExecuteNextAvatar(object parameter)
        {
            _currentAvatarIndex = (_currentAvatarIndex + 1) % _avatars.Count;
            OnPropertyChanged(nameof(CurrentAvatarPath));
        }

        private void ExecutePreviousAvatar(object parameter)
        {
            _currentAvatarIndex = (_currentAvatarIndex - 1 + _avatars.Count) % _avatars.Count;
            OnPropertyChanged(nameof(CurrentAvatarPath));
        }

        private bool CanCreate(object parameter)
        {
            if (string.IsNullOrWhiteSpace(PlayerName))
                return false;

            return !PlayerName.Trim().Contains(" ");
        }

        private void ExecuteCreate(object parameter)
        {
            var newUser = new User(PlayerName.Trim(), CurrentAvatarPath);
            _userService.AddUser(newUser);
            CloseRequested?.Invoke();
        }

        private void ExecuteCancel(object parameter)
        {
            CloseRequested?.Invoke();
        }
    }
}
