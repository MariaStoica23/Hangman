using Hangman.Commands;
using Hangman.Models;
using Hangman.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Hangman.ViewModels
{
    public class StatisticsViewModel : BaseViewModel
    {
        private readonly UserService _userService;
        private readonly List<UserStatDisplay> _allStatsRaw = new();
        private string _selectedCategory = "ALL";
        private ObservableCollection<UserStatDisplay> _filteredStats;

        public Action BackRequested { get; set; }
        public ObservableCollection<string> Categories { get; } = new();
        public ObservableCollection<UserStatDisplay> FilteredStats
        {
            get => _filteredStats;
            set => SetProperty(ref _filteredStats, value);
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    ApplyFilter();
                }
            }
        }

        public StatisticsViewModel(UserService userService)
        {
            _userService = userService;
            BackCommand = new RelayCommand(ExecuteBack);
            LoadInitialData();
        }


        public ICommand BackCommand { get; }


        private void LoadInitialData()
        {
            var users = _userService.LoadUsers();
            _allStatsRaw.Clear();
            Categories.Clear();

            Categories.Add("ALL");
            var categorySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var user in users)
            {
                if (user.Statistics == null) 
                    continue;

                foreach (var stat in user.Statistics)
                {
                    _allStatsRaw.Add(new UserStatDisplay
                    {
                        Username = user.Name,
                        Category = stat.CategoryName,
                        GamesPlayed = stat.GamesPlayed,
                        GamesWon = stat.GamesWon
                    });

                    if (!string.Equals(stat.CategoryName, "ALL", StringComparison.OrdinalIgnoreCase))
                    {
                        categorySet.Add(stat.CategoryName);
                    }
                }
            }

            foreach (var cat in categorySet.OrderBy(c => c))
            {
                Categories.Add(cat);
            }

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var query = _selectedCategory == "ALL"
                ? _allStatsRaw
                : _allStatsRaw.Where(s => s.Category.Equals(_selectedCategory, StringComparison.OrdinalIgnoreCase));

            var sorted = query.OrderByDescending(s => s.GamesWon)
                              .ThenByDescending(s => s.GamesPlayed)
                              .ToList();

            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].No = i + 1;
            }

            FilteredStats = new ObservableCollection<UserStatDisplay>(sorted);
        }

        private void ExecuteBack(object parameter)
        {
            BackRequested?.Invoke();
        }
    }
}
