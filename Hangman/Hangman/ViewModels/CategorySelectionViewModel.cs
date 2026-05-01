using Hangman.Commands;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class CategorySelectionViewModel : BaseViewModel
    {
        public Action BackRequested { get; set; }
        public Action<string> CategorySelected { get; set; }

        public CategorySelectionViewModel()
        {
            CategoryCommand = new RelayCommand(ExecuteCategorySelection);
            BackCommand = new RelayCommand(ExecuteBack);
        }

        public ICommand CategoryCommand { get; }
        public ICommand BackCommand { get; }

        private void ExecuteCategorySelection(object parameter)
        {
            if (parameter is string category)
            {
                CategorySelected?.Invoke(category);
            }
        }

        private void ExecuteBack(object parameter)
        {
            BackRequested?.Invoke();
        }
    }
}
