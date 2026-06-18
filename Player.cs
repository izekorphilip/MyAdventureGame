public class Player
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Score { get; set; }

    public Player(string name)
    {
        Name = name;
        Health = 100;
        Score = 0;
    }

    public void DisplayStats()
    {
        Console.WriteLine($"\n{Name}");
        Console.WriteLine($"Health: {Health}");
        Console.WriteLine($"Score: {Score}");
    }
}