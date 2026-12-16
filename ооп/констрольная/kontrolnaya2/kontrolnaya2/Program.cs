using System;
interface IProduct
{
    public string Name {  get; set; }
    public string Category { get; set; }
    public Dimensions Size {  get; set; }
    public void GetInfo();
}
public struct Dimensions
{
    public double Weight;
    public double Volume;
    public Dimensions(double weight, double volume)
    {
        Weight = weight;
        Volume = volume;
    }
}
class Product : IProduct
{
    static public int Count;
    string name;
    string category;
    Dimensions size;
    private int _quantity;
    private double _price;
    public const int MinStock = 10;
    public Product(int quantity)
    {
        this._quantity = quantity;
    }
    public double Price
    {
        get { return _price; }
        set {
            if (value <= 0 && value >= 10000)
            {
                throw new Exception("Цена должна быть в диапозоне от 0 до 10000");
            }
            else
            {
                _price = value;
            }}
    }
    public string Name 
    {
        get { return name; }
        set { name = value; } 
    }
    public string Category 
    {
        get { return category; } 
        set {  category = value; }
    }
    public Dimensions Size 
    { 
        get { return size; }
        set {  size = value; }
    }
    public double CalculateTotalCost (double percent)
    {
        return _quantity * Price * percent / 100;
    }
    public void GetInfo()
    {
        Console.WriteLine($"Товар: {name} Категория: {category} Цена: {Price} Колличество: {_quantity} Вес: {size.Weight} кг Объём: {size.Volume} метров квадратных");
    }
}
class Program
{
    static void Main()
    {
        Product phone = new Product(300);
        phone.Price = 2000;
        phone.Name = "телефон";
        phone.Category = "электронника";
        phone.Size = new Dimensions(0.2, 0.4);
        Product.Count += 1;
        Product labtop = new Product(250);
        labtop.Price = 4500;
        labtop.Name = "ноутбук";
        labtop.Category = "электронника";
        labtop.Size = new Dimensions(1.3, 1.2);
        Product.Count += 1;
        Product table = new Product(250);
        table.Price = 1000;
        table.Name = "стол";
        table.Category = "мебель";
        table.Size = new Dimensions(7.8, 5.5);
        Product.Count += 1;
        Product apple = new Product(250);
        apple.Price = 54;
        apple.Name = "яблоко";
        apple.Category = "фрукты";
        apple.Size = new Dimensions(0.1, 0.2);
        Product.Count += 1;
        Product orange = new Product(250);
        orange.Price = 1000001;
        orange.Name = "апельсин";
        orange.Category = "фрукты";
        orange.Size = new Dimensions(0.1, 0.2);
        Product.Count += 1;
        Console.WriteLine(phone.CalculateTotalCost(55));
        Console.WriteLine(labtop.CalculateTotalCost(44));
        Console.WriteLine($"Колличество созданных объектов: {Product.Count}");
        phone.GetInfo();
        labtop.GetInfo();
        Queue<Product> queue = new Queue<Product>();
        queue.Enqueue(phone);
        queue.Enqueue(labtop);
        queue.Enqueue(table);
        queue.Enqueue(apple);
        queue.Enqueue(orange);
        queue.Dequeue();
    }
}