namespace Hangman.Models
{
    public class User
    {
        public string Name { get; set; }
        public string ProfileImagePath { get; set; }
        public List<CategoryStat> Statistics { get; set; } = new List<CategoryStat>();


        public User() { }

        public User(string name, string profileImagePath)
        {
            Name = name;
            ProfileImagePath = profileImagePath;
            Statistics = new List<CategoryStat>();
        }


        public void UpdateStatistics(string category, bool isWin)
        {
            var stat = Statistics.FirstOrDefault(s => s.CategoryName == category);
            if (stat == null)
            {
                stat = new CategoryStat(category);
                Statistics.Add(stat);
            }

            stat.GamesPlayed++;
            if (isWin) 
                stat.GamesWon++;
        }

        public override bool Equals(object obj)
        {
            return obj is User user && Name == user.Name;
        }
    }
}
