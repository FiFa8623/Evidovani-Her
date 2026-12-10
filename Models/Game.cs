using Microsoft.VisualBasic;

namespace Main {
    public class Game {
        private static int dalsiId = 1;

        public int Id {get; private set;}
        public string Name {get; set;}
        public int YearReleased {get; set;}
        public string Genre {get; set;}

        public Game(string Name, int YearReleased, string Genre)
        {
            this.Id = dalsiId++;
            this.Name = Name;
            this.YearReleased = YearReleased;
            this.Genre = Genre;
        }

        public virtual string GetInfo()
        {
            return $"Id: {Id}, Name: {Name}, Year released: {YearReleased}, Genre: {Genre}";
        }

        public int GetAge()
        {
            return DateTime.Now.Year - this.YearReleased;
        }
    }
}