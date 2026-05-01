using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class GameStatusViewModel : BaseViewModel
    {
        public string Title { get; init; }
        public string MainMessage { get; init; }
        public string SubMessage { get; init; }
        public string LeftIcon { get; init; }
        public string RightIcon { get; init; }
        public string ButtonText { get; init; }
        public ICommand ActionCommand { get; init; }

        public GameStatusViewModel(string title, string main, string sub, string left, string right, string btn, ICommand action)
        {
            Title = title;
            MainMessage = main;
            SubMessage = sub;
            LeftIcon = left;
            RightIcon = right;
            ButtonText = btn;
            ActionCommand = action;
        }
    }
}
