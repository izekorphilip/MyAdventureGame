// See https://aka.ms/new-console-template for more information

using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TEXT ADVENTURE GAME ===");

        Console.Write("Enter your name: ");
        string playerName = Console.ReadLine();

        Player player = new Player(playerName);

        bool playing = true;

        while (playing)
        {
            Console.WriteLine("\n1. Explore");
            Console.WriteLine("2. View Stats");
            Console.WriteLine("3. Save Score");
            Console.WriteLine("4. Exit");

            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Explore(player);
                    break;

                case "2":
                    player.DisplayStats();
                    break;

                case "3":
                    SaveScore(player);
                    break;

                case "4":
                    playing = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void Explore(Player player)
    {
        Enemy goblin = new Enemy("Goblin", 15);

        Console.WriteLine("\nA Goblin appears!");

        player.Health -= goblin.Damage;
        player.Score += 20;

        Console.WriteLine($"The {goblin.Name} attacked!");
        Console.WriteLine($"You lost {goblin.Damage} health.");
        Console.WriteLine("You gained 20 points.");
    }

    static void SaveScore(Player player)
    {
        string data = $"{player.Name},{player.Score}";

        File.AppendAllText("scores.txt",
            data + Environment.NewLine);

        Console.WriteLine("Score saved.");
    }
}