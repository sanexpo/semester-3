//вариант 1 Подгурский Александр
interface IProcessor
{
    public double GetActualPrice(double sale);
}
abstract class BaseProcessor
{
    public virtual int Postavka(int n)
    {
        Console.WriteLine("Добавлено");
        return n + 10;
    }
}
class ProductBox : BaseProcessor, IProcessor
{
    static int Id = 354637;
    private int Quantity;
    private double Price; //{ get {return Price;} set { if (price < 0) { Console.WriteLine("Цена отрицательная")  else Price = Price; } }  };
    public ProductBox (int quantity, double price)
    {
        Quantity = quantity;
        Price = price;
    }
    public double GetActualPrice(double sale)
    {
        if (sale > 0 && sale < 100)
        {
            Price = Price * sale / 100;
        }
        return Price;
    }
    public static string GetPrice(ProductBox box)
    {
        return $"id: {Id} price:{(box.Price * box.Quantity)}";
    }
    public override int Postavka(int n)
    {
        Quantity += n;
        Console.WriteLine($"Добавлено {n} товаров, всего: {Quantity}");
        return Quantity + n;
    }
}

class Programm
{
    static void Main()
    {
        //1 
        (int, double, bool, char) kortegh = (1, 2.3, true, 'a');

        //3
        ProductBox apple = new ProductBox(3, 45.5);
        Console.WriteLine(apple.GetActualPrice(50));
        Console.WriteLine(ProductBox.GetPrice(apple));

        //4
        apple.Postavka(25);
    }
}