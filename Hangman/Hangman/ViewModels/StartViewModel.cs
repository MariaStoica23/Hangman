using Hangman.Commands;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class StartViewModel : BaseViewModel
    {
        public Action PlayRequested { get; set; }
        public Action ExitRequested { get; set; }

        public StartViewModel()
        {
            PlayCommand = new RelayCommand(ExecutePlay);
            ExitCommand = new RelayCommand(ExecuteExit);
        }

        public ICommand PlayCommand { get; }
        public ICommand ExitCommand { get; }

        private void ExecutePlay(object parameter)
        {
            PlayRequested?.Invoke();
        }

        private void ExecuteExit(object parameter)
        {
            ExitRequested?.Invoke();
        }
    }
}
