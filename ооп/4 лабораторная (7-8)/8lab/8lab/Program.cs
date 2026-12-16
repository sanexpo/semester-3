/*
1. Создайте структуру TrainSchedule с полями: номер поезда, 
станция отправления, станция прибытия, время отправления, время в пути. 
Реализуйте метод для расчета времени прибытия. 
Создайте массив из 5 поездов и найдите самый быстрый.
2. Создайте перечисление CoffeeSize (Small=1, Medium=2, Large=3) 
и CoffeeType (Espresso, Americano, Latte, Cappuccino). 
Напишите метод, который принимает тип и размер и возвращает 
итоговую цену (базовые цены задайте сами). 
*/
using System;
public struct TrainSchedule
{
    public string TrainNumber;
    public string DepartureStation;
    public string ArrivalStation;
    public TimeSpan DepartureTime;
    public TimeSpan TravelTime;
    public TrainSchedule(string trainNumber, string departureStation, string arrivalStation, TimeSpan departureTime, TimeSpan travelTime)
    {
        TrainNumber = trainNumber;
        DepartureStation = departureStation;
        ArrivalStation = arrivalStation;
        DepartureTime = departureTime;
        TravelTime = travelTime;
    }
    public TimeSpan GetArrivalTime()
    {
        TimeSpan arrival = DepartureTime + TravelTime;
        return TimeSpan.FromTicks(arrival.Ticks % TimeSpan.FromDays(1).Ticks);
    }
    public void DisplayInfo()
    {
        TimeSpan arrivalTime = GetArrivalTime();
        Console.WriteLine($"Поезд #{TrainNumber}: {DepartureStation} -> {ArrivalStation}");
        Console.WriteLine($"  Отправление: {DepartureTime:hh\\:mm}, В пути: {TravelTime:hh\\:mm}, Прибытие: {arrivalTime:hh\\:mm}");
    }
}
/*
2. Создайте перечисление CoffeeSize (Small=1, Medium=2, Large=3) 
и CoffeeType (Espresso, Americano, Latte, Cappuccino). 
Напишите метод, который принимает тип и размер и возвращает 
итоговую цену (базовые цены задайте сами).  
*/
public enum CoffeeSize
{
    Small = 1,
    Medium,
    Large
}
public enum CoffeeType
{
    Espresso,
    Americano,
    Latte,
    Cappuccino
}
public static class CoffeeCalculator
{
    public static decimal CalculatePrice(CoffeeType type, CoffeeSize size)
    {
        decimal typePrice;
        switch(type)
        {
            case CoffeeType.Espresso:
                typePrice = 120.0m;
                break;
            case CoffeeType.Americano:
                typePrice = 140.0m;
                break;
            case CoffeeType.Latte:
                typePrice = 180.0m;
                break;
            case CoffeeType.Cappuccino:
                typePrice = 190.0m;
                break;
            default:
                typePrice = 100.0m;
                break;
        }
        decimal sizeCoefficient;
        switch (size)
        {
            case CoffeeSize.Small:
                sizeCoefficient = 1.0m;
                break;
            case CoffeeSize.Medium:
                sizeCoefficient = 1.3m;
                break;
            case CoffeeSize.Large:
                sizeCoefficient = 1.6m;
                break;
            default:
                sizeCoefficient = 1.0m;
                break;
        }
        return typePrice * sizeCoefficient;
    }
}
class Progarmm
{
    static void Main()
    {
        Console.WriteLine("1 задание");

        TrainSchedule[] trains = new TrainSchedule[5];
        trains[0] = new TrainSchedule("012А", "Минск", "Санкт-Петербург", new TimeSpan(8, 30, 0), new TimeSpan(4, 15, 0));
        trains[1] = new TrainSchedule("104С", "Минск", "Москва", new TimeSpan(12, 0, 0), new TimeSpan(23, 30, 0));
        trains[2] = new TrainSchedule("030П", "Минск", "Витебск", new TimeSpan(21, 45, 0), new TimeSpan(14, 10, 0));
        trains[3] = new TrainSchedule("742В", "Минск", "Гродно", new TimeSpan(7, 15, 0), new TimeSpan(6, 20, 0));
        trains[4] = new TrainSchedule("054Т", "Минск", "Брест", new TimeSpan(18, 50, 0), new TimeSpan(11, 40, 0));
        Console.WriteLine("Список всех поездов:");
        foreach (var train in trains)
        {
            train.DisplayInfo();
            Console.WriteLine();
        }
        int fastestIndex = 0;
        for (int i = 1; i < trains.Length; i++)
        {
            if (trains[i].TravelTime < trains[fastestIndex].TravelTime)
            {
                fastestIndex = i;
            }
        }
        Console.WriteLine("Самый быстрый поезд:");
        trains[fastestIndex].DisplayInfo();

        Console.WriteLine("2 задание");

        CoffeeType type1 = CoffeeType.Cappuccino;
        CoffeeSize size1 = CoffeeSize.Large;
        decimal price1 = CoffeeCalculator.CalculatePrice(type1, size1);
        Console.WriteLine($"Заказ: {type1} (Размер: {size1})");
        Console.WriteLine($"Итоговая цена: {price1} руб.\n");

        CoffeeType type2 = CoffeeType.Espresso;
        CoffeeSize size2 = CoffeeSize.Small;
        decimal price2 = CoffeeCalculator.CalculatePrice(type2, size2);
        Console.WriteLine($"Заказ: {type2} (Размер: {size2})");
        Console.WriteLine($"Итоговая цена: {price2} руб.\n");

        Console.WriteLine("Прайс-лист на кофе (Средний размер):");
        foreach (CoffeeType coffee in Enum.GetValues(typeof(CoffeeType)))
        {
            decimal p = CoffeeCalculator.CalculatePrice(coffee, CoffeeSize.Medium);
            Console.WriteLine($"- {coffee} (Medium): {p} руб.");
        }
    }
}