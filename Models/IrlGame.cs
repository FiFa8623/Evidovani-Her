namespace Main {
    public class IrlGame : Game {
        public int NumberOfPlayers {get; set;}

        public int MinimalAge {get; set;} 

        public IrlGame(string Name, int YearReleased, string Genre, int NumberOfPlayers, int MinimalAge)
        :base(Name, YearReleased, Genre)
        {
            this.NumberOfPlayers = NumberOfPlayers;
            this.MinimalAge = MinimalAge;
        }
        
        public override string GetInfo()
        {
            return $"Id: {Id}, Name: {Name}, Year released: {YearReleased}, Genre: {Genre}, Number of players: {NumberOfPlayers}, Minimal age: {MinimalAge}";
        }

    }
}