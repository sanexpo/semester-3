/*
1. Создайте обобщенный интерфейс IStatisticCollection<T> с операциями: 
Add(T item), GetAverage() (где T — числовой тип), GetMin(), GetMax(), GetSum().
2. Реализуйте обобщенный класс StatisticCollection<T> где T :
struct, IComparable<T>, который наследует интерфейс IStatisticCollection<T>.
Внутри используйте массив для хранения элементов. 
Реализуйте методы интерфейса с обработкой исключений (пустая коллекция) и 
блоком finally для логирования. Проверьте работу с типами int, float, double. 
*/
using System;
using System.ComponentModel;
public class EmptyCollectionException : Exception
{
    public EmptyCollectionException(string message) : base(message) { }
}
interface IStatisticCollection<T>
{
    void Add(T item);
    double GetAverage();
    T GetMin();
    T GetMax();
    T GetSum();

}
class StatisticCollection<T> : IStatisticCollection<T> where T : struct, IComparable<T>
{
    private T[] items = new T[6];
    private int count = 0;
    public void Add(T item)
    {
        items[count] = item;
        count++;
    }
    public double GetAverage()
    {
        try 
        {
            CheckNotEmpty();
            return Convert.ToDouble((object)CalcSum()) / count;
        }
        finally
        {
            Console.WriteLine("GetAverage() завершен");
        }
    }
    public T GetMin()
    {
        try
        {
            CheckNotEmpty();
            T min = items[0];
            for (int i = 1; i < count; i++)
                if (items[i].CompareTo(min) < 0)
                    min = items[i];
            return min;
        }
        finally
        {
            Console.WriteLine("GetMin() завершен");
        }
    }
    public T GetMax()
    {
        try
        {
            CheckNotEmpty();
            T max = items[0];
            for (int i = 1; i < count; i++)
                if (items[i].CompareTo(max) > 0)
                    max = items[i];
            return max;
        }
        finally
        {
            Console.WriteLine("GetMax() завершен");
        }
    }
    public T GetSum()
    {
        try 
        {
            CheckNotEmpty();
            return CalcSum();
        }
        finally
        {
            Console.WriteLine("GetSum() завершён");
        }
    }
    private void CheckNotEmpty()
    {
        if (count == 0)
            throw new EmptyCollectionException("Коллекция пуста: статистику вычислить нельзя");
    }
    private T CalcSum()
    {
        dynamic sum = default(T);
        for (int i = 0; i < count; i++)
            sum += (dynamic)items[i];
        return (T)sum;
    }
}
class Programm
{
    static void Main()
    {
        Console.WriteLine("Тип int");
        StatisticCollection<int> intCol = new StatisticCollection<int>();
        intCol.Add(5);
        intCol.Add(3);
        intCol.Add(9);
        intCol.Add(1);
        intCol.Add(7);
        Console.WriteLine($"Сумма:    {intCol.GetSum()}");
        Console.WriteLine($"Среднее:  {intCol.GetAverage()}");
        Console.WriteLine($"Минимум:  {intCol.GetMin()}");
        Console.WriteLine($"Максимум: {intCol.GetMax()}");
        Console.WriteLine();

        Console.WriteLine("Тип float");
        StatisticCollection<float> floatCol = new StatisticCollection<float>();
        floatCol.Add(2.5f);
        floatCol.Add(4.5f);
        floatCol.Add(1.5f);
        floatCol.Add(3.5f);
        Console.WriteLine($"Сумма:    {floatCol.GetSum()}");
        Console.WriteLine($"Среднее:  {floatCol.GetAverage()}");
        Console.WriteLine($"Минимум:  {floatCol.GetMin()}");
        Console.WriteLine($"Максимум: {floatCol.GetMax()}");
        Console.WriteLine();

        Console.WriteLine("Тип double");
        StatisticCollection<double> doubleCol = new StatisticCollection<double>();
        doubleCol.Add(10.5);
        doubleCol.Add(20.25);
        doubleCol.Add(3.75);
        doubleCol.Add(6.5);
        Console.WriteLine($"Сумма:    {doubleCol.GetSum()}");
        Console.WriteLine($"Среднее:  {doubleCol.GetAverage()}");
        Console.WriteLine($"Минимум:  {doubleCol.GetMin()}");
        Console.WriteLine($"Максимум: {doubleCol.GetMax()}");
        Console.WriteLine();

        Console.WriteLine("Пустая коллекция");
        StatisticCollection<int> empty = new StatisticCollection<int>();
        try
        {
            Console.WriteLine(empty.GetAverage());
        }
        catch (EmptyCollectionException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}