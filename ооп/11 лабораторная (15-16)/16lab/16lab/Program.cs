/*
1. Создайте атрибут PriorityAttribute для определения приоритета выполнения методов (целое число)
. Напишите метод, который вызывает все методы класса в порядке возрастания приоритета.
2. Реализуйте атрибут RangeAttribute, который проверяет, находится ли числовое значение 
поля в заданном диапазоне. 
*/
using System.Reflection;
[AttributeUsage(AttributeTargets.Method)]
class PriorityAttribute : Attribute
{
    public int Priority { get; }
    public PriorityAttribute(int priority)
    {
        Priority = priority;
    }
}
[AttributeUsage(AttributeTargets.Field)]
class RangeAttribute : Attribute
{
    public double Min { get; }
    public double Max { get; }
    public RangeAttribute(double min, double max)
    {
        Min = min;
        Max = max;
    }
    public bool IsValid(double value)
    {
        return value >= Min && value <= Max;
    }
}
class Task
{
    [Range(1, 100)]
    public int Quantity = 10;
    [Range(0, 1000)]
    public double Price = -5;
    [Priority(2)]
    public void Two()
    {
        Console.WriteLine("Приоритет 2");
    }
    [Priority(1)]
    public void One()
    {
        Console.WriteLine("Приоритет 1");
    }
}
class Program
{
    static void RunPriority(object obj)
    {
        var methods = from method in obj.GetType().GetMethods()
                      let priority = method.GetCustomAttribute<PriorityAttribute>()
                      where priority != null
                      orderby priority.Priority
                      select method;
        foreach (var method in methods)
        {
            method.Invoke(obj, null);
        }
    }
    static void CheckRanges(object obj)
    {
        foreach (var field in obj.GetType().GetFields())
        {
            var range = field.GetCustomAttribute<RangeAttribute>();
            if (range == null)
                continue;
            double value = Convert.ToDouble(field.GetValue(obj));
            string result = range.IsValid(value) ? "в диапазоне" : "вне диапазона";
            Console.WriteLine($"{field.Name} = {value} — {result}");
        }
    }
    static void Main()
    {
        var example = new Task();
        RunPriority(example);
        CheckRanges(example);
    }
}