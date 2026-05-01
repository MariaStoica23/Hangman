namespace Hangman.Models
{
    public class CategoryStat
    {
        public string CategoryName { get; set; }
        public int GamesPlayed { get; set; }
        public int GamesWon { get; set; }

        public CategoryStat() { }

        public CategoryStat(string categoryName)
        {
            CategoryName = categoryName;
            GamesPlayed = 0;
            GamesWon = 0;
        }
    }
}
