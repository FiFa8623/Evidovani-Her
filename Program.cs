using System.Reflection.Metadata;
using System.Text.Json;

namespace Main
{
    class Program
    {
        static void Main(string[] args)
        {
            int userInput;
            string jsonString = File.ReadAllText("library.json");
            GameLibrary? library =
            JsonSerializer.Deserialize<GameLibrary>(jsonString);
            // GameLibrary library = new GameLibrary();
            while (true)
            {
                ShowMenu();
                do
                {
                    Console.WriteLine("Zadej akci:");

                    if (!int.TryParse(Console.ReadLine(), out userInput) || userInput < 0 || userInput > 5)
                    {
                        Console.WriteLine("spatny vstup");
                        userInput = -1;
                    }

                } while (userInput < 0 || userInput > 5);
                switch (userInput)
                {
                    case 0:
                        string json = JsonSerializer.Serialize<GameLibrary>(library);
                        File.WriteAllText("library.json", json);
                        return;

                    case 1:
                        int inputYear;
                        string inputName;
                        string inputGenre;
                        string inputPlatform;
                        string inputPublisher;

                        System.Console.WriteLine("zadej jmenno hry:");
                        inputName = Console.ReadLine();

                        do
                        {
                            Console.WriteLine("Zadej rok vydani:");

                            if (!int.TryParse(Console.ReadLine(), out inputYear))
                            {
                                Console.WriteLine("spatny vstup");
                                inputYear = -1;
                            }

                        } while (inputYear < 0);

                        System.Console.WriteLine("zadej zanr hry:");
                        inputGenre = Console.ReadLine();

                        System.Console.WriteLine("zadej platformu hry:");
                        inputPlatform = Console.ReadLine();

                        System.Console.WriteLine("zadej vydavatele hry:");
                        inputPublisher = Console.ReadLine();

                        DigitalGame digitalHra = new DigitalGame(inputName, inputYear, inputGenre, inputPlatform, inputPublisher);
                        library.AddGame(digitalHra);
                        break;

                    case 2:
                        System.Console.WriteLine("zadej jmenno hry:");
                        inputName = Console.ReadLine();

                        int inputNumberOfPlayers;
                        int inputMinimalAge;

                        do
                        {
                            Console.WriteLine("Zadej rok vydani:");

                            if (!int.TryParse(Console.ReadLine(), out inputYear))
                            {
                                Console.WriteLine("spatny vstup");
                                inputYear = -1;
                            }

                        } while (inputYear < 0);

                        System.Console.WriteLine("zadej zanr hry:");
                        inputGenre = Console.ReadLine();

                        do
                        {
                            Console.WriteLine("Zadej pocet hracu:");

                            if (!int.TryParse(Console.ReadLine(), out inputNumberOfPlayers))
                            {
                                Console.WriteLine("spatny vstup");
                                inputNumberOfPlayers = -1;
                            }

                        } while (inputNumberOfPlayers < 0);

                        do
                        {
                            Console.WriteLine("Zadej minimalni vek:");

                            if (!int.TryParse(Console.ReadLine(), out inputMinimalAge))
                            {
                                Console.WriteLine("spatny vstup");
                                inputMinimalAge = -1;
                            }

                        } while (inputMinimalAge < 0);

                        IrlGame irlHra = new IrlGame(inputName, inputYear, inputGenre, inputNumberOfPlayers, inputMinimalAge);
                        library.AddGame(irlHra);
                        break;

                    case 3:
                        System.Console.WriteLine("List of all games:");
                        foreach (Game game in library.Games)
                        {
                            System.Console.WriteLine(game.GetInfo());
                        }
                        break;

                    case 4:
                        System.Console.WriteLine("zadej jmeno hry kterou chces vypsat:");
                        string input = Console.ReadLine();

                        foreach (Game game in library.Games)
                        {
                            if (game.Name == input)
                            {
                                System.Console.WriteLine(game.GetInfo());
                            }
                            else
                            {
                                System.Console.WriteLine("tato hra neni v listu");
                            }

                        }
                        break;

                    case 5:
                        System.Console.WriteLine("zadej jmeno hry kterou chces smazat:");
                        input = Console.ReadLine();

                        Game? game1 = library.GetGame(input);

                        if (game1 != null)
                        {
                            library.Games.Remove(game1);
                            Console.WriteLine("Hra byla odstranena.");
                        }
                        else
                        {
                            Console.WriteLine("Tato hra neni v listu.");
                        }

                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n===== GAME LIBRARY =====");
            Console.WriteLine("1. Add game (digital)");
            Console.WriteLine("2. Add game (irl)");
            Console.WriteLine("3. List all games");
            Console.WriteLine("4. List game by name");
            Console.WriteLine("5. Delete game from list");
            Console.WriteLine("0. Ukončit program");
        }

        static void case1()
        {

        }
    }
}
