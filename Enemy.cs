public class Enemy
{
    public string Name { get; set; }
    public int Damage { get; set; }

    public Enemy(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }
}