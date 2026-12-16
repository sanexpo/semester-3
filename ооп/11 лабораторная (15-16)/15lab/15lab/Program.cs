/*
1. Создайте класс Order с полями orderId, customer, amount. 
Добавьте методы Process() и Cancel(). Используя рефлексию, 
определите, есть ли у класса статические методы.
2. Получите список всех свойств класса Order и выведите их типы. 
*/
using System.Reflection;
class Order
{
    private int orderId;
    public int OrderId
    {
        get { return orderId; }
    }
    public string Customer
    {
        get { return customer; }
    }
    public decimal Amount
    {
        get { return  amount; }
    }
    private string customer;
    private decimal amount;
    public Order (int orderId, string customer, decimal amount)
    {
        this.orderId = orderId;
        this.customer = customer;
        this.amount = amount;
    }
    public void Process()
    {
        Console.WriteLine($"Заказ №{orderId} обработан.");
    }
    public void Cancel()
    {
        Console.WriteLine($"Заказ №{orderId} отменён.");
    }

}
class Program
{
    static void Main()
    {
        Type orderType = typeof(Order);
        MethodInfo[] staticMetods = orderType.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        Console.WriteLine(staticMetods.Length > 0 ? "У класса есть статические методы" : "У класса нет статических методов");

        Console.WriteLine("\nСвойства и их типы:");
        PropertyInfo[] properties = orderType.GetProperties();
        foreach (PropertyInfo property in properties)
        {
            Console.WriteLine($"{property.Name} — {property.PropertyType.Name}");
        }
    }
}