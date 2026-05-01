using Hangman.Commands;
using Hangman.Models;
using Hangman.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class ResumeGameViewModel : BaseViewModel
    {
        private readonly GamePersistenceService _persistenceService;
        private GameState _selectedGame;

        public Action<GameState> GameSelected { get; set; }
        public Action CancelRequested { get; set; }
        public ObservableCollection<GameState> SavedGames { get; }
        public GameState SelectedGame
        {
            get => _selectedGame;
            set => SetProperty(ref _selectedGame, value);
        }

        public ResumeGameViewModel(User user, GamePersistenceService persistenceService)
        {
            _persistenceService = persistenceService;

            var saves = _persistenceService.GetSavesForUser(user.Name);
            SavedGames = new ObservableCollection<GameState>(saves);

            LoadCommand = new RelayCommand(ExecuteLoad, _ => SelectedGame != null);
            CancelCommand = new RelayCommand(ExecuteCancel);
        }

        public ICommand LoadCommand { get; }
        public ICommand CancelCommand { get; }

        private void ExecuteLoad(object parameter)
        {
            GameSelected?.Invoke(SelectedGame);
        }

        private void ExecuteCancel(object parameter)
        {
            CancelRequested?.Invoke();
        }
    }
}
