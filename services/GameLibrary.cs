using System.Reflection.Metadata;

namespace Main
{
    public class GameLibrary
    {
        public List<Game> Games { get; set; } = new List<Game>();

        public void AddGame(Game Added)
        {
             Games.Add(Added);
        }

        public void RemoveGame(string name)
        {
            Games.RemoveAll(g => g.Name == name);    
        }

        public List<Game> GetGames()
        {
            return Games;
        }

        public Game? GetGame(string name)
        {
            return Games.Find(g => g.Name == name);
        }
    }


}   