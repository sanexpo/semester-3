/*1. Используя Func<T, TResult>, создайте цепочку преобразований (число -> строка -> длина строки).
2. Создайте класс Auction с событием BidPlaced. При новой ставке уведомляйте всех участников. 
Реализуйте логику повышения ставки.
*/
using System;
class BidEventArgs
{
    public string Bidder { get; set; }
    public decimal Amount { get; set; }
    public BidEventArgs(string bidder, decimal amount)
    {
        Bidder = bidder;
        Amount = amount;
    }
}
delegate void BidHandler(object sender, BidEventArgs e);
class Auction
{
    private decimal currentBid;
    private decimal step;
    public Auction(decimal startPrice, decimal step)
    {
        currentBid = startPrice;
        this.step = step;
    }
    public event BidHandler BidPlaced;
    public void PlaceBid(string bidder, decimal amount)
    {
        if (amount < currentBid + step)
        {
            Console.WriteLine($"\n{bidder}: {amount} руб. - ставка отклонена (минимум {currentBid + step})");
            return;
        }
        currentBid = amount;
        Console.WriteLine($"\n{bidder} делает ставку {amount} руб.");
        BidPlaced?.Invoke(this, new BidEventArgs(bidder, amount));
    }
}
class Participant
{
    private string name;
    public Participant(string name)
    {
        this.name = name;
    }
    public void Auction_BidPlaced(object sender, BidEventArgs e)
    {
        Console.WriteLine($"  [{name}]: новая ставка от {e.Bidder} - {e.Amount} руб.");
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1");
        Console.WriteLine("Цепочка преобразований");
        Func<int, string> numberToString = n => $"{n}";
        Func<string, int> stringToLength = s => s.Length;
        Func<int, int> chain = n => stringToLength(numberToString(n));
        int[] numbers = { 5, 42, 1567, 2500, 787878 };
        foreach (int i in numbers)
        {
            Console.WriteLine($"{i} -> \'{numberToString(i)}\' -> {chain(i)}");
        }
        Console.WriteLine("\n\n\nЗадание 2");
        Auction auction = new Auction(1000, 100);
        Participant ivan = new Participant("Иван");
        Participant alex = new Participant("Мария");
        auction.BidPlaced += ivan.Auction_BidPlaced;
        auction.BidPlaced += alex.Auction_BidPlaced;
        auction.PlaceBid("Иван", 1100);
        auction.PlaceBid("Мария", 1150); 
        auction.PlaceBid("Мария", 1300);
        Console.WriteLine("\nОтписка Ивана...");
        auction.BidPlaced -= ivan.Auction_BidPlaced;
        auction.PlaceBid("Иван", 1500);
    }
}