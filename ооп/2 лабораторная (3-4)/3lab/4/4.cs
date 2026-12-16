using System;
class Player
{
    public string name;
    public int health;
    public byte level;
    public Player()
    {
        name = "Неизвестно";
        health = 0;
        level = 0;
    }
    public Player(string name)
    {
        this.name = name;
        this.health = 100;
        this.level = 1;
    }
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public int Health
    {
        get { return health; }
        set {  health = value; }
    }
    public byte Level
    {
        get { return level; }
        set {  level = value; }
    }
    public void TakeDamage(int damage)
    {
        if (damage >= health)
        {
            health = 0;
        }
        else
        {
            health -= damage;
        }
    }
    public void Heal(int amount)
    {
        if (health + amount >= 100)
        {
            health = 100;
        }
        else
        {
            health += amount;
        }
    }
    public void LevelUp()
    {
        level++;
    }
    public void Info()
    {
        Console.WriteLine($"Имя игрока: {name}");
        Console.WriteLine($"Здоровье: {health}");
        Console.WriteLine($"Уровень: {level}");
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Player player1 = new Player();
        player1.Name = "Player 1";
        player1.Health = 89;
        player1.Level = 5;
        player1.Info();

        Player player2 = new Player("Player 2");
        player2.Info();

        player1.TakeDamage(55);
        player1.LevelUp();
        player1.Info();
        player2.Info();
        player1.Heal(34);
        player1.LevelUp();
        player2.Info();
        player1.Info();
    }
}
/*
 1. Создайте класс Player с полями name, health (0-100) и level. 
Добавьте методы TakeDamage(int damage) (уменьшает здоровье, но не ниже 0) 
и Heal(int amount) (увеличивает здоровье, но не выше 100). 
Создайте игрока, нанесите урон, полечите и выведите здоровье.
2. Добавьте конструктор, принимающий имя. Здоровье 100, уровень 1. 
Добавьте свойства для полей. Добавьте метод LevelUp(), увеличивающий уровень на 1.
*/