using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Hangman.Models
{
    public class LetterItem : INotifyPropertyChanged
    {
        public char Character { get; init; }

        private bool _isEnabled = true;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled == value) 
                    return;

                _isEnabled = value;
                OnPropertyChanged();
            }
        }


        public LetterItem(char character)
        {
            Character = char.ToUpper(character);
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
