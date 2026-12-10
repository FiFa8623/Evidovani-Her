namespace Main {
    public class DigitalGame : Game {
        public string Platform {get; set;}

        public string Publisher {get; set;} 

        public DigitalGame(string Name, int YearReleased, string Genre, string Platform, string Publisher)
        :base(Name, YearReleased, Genre)
        {
            this.Platform = Platform;
            this.Publisher = Publisher;
        }
        
        public override string GetInfo()
        {
            return $"Id: {Id}, Name: {Name}, Year released: {YearReleased}, Genre: {Genre}, Platform: {Platform}, Publisher: {Publisher}";
        }

    }
}