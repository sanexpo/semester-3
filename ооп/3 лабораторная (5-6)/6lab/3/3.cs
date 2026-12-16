using System;
using System.Collections.Generic;
public abstract class Building
{
    private string _address;
    private double _area;
    private int _floors;   
    public string Address
    {
        get { return _address; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Адрес не может быть пустым");
            _address = value;
        }
    }
    public int Floors
    {
        get { return _floors; }
    }
    public double Area
    {
        get { return _area; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Площадь должна быть положительной");
            _area = value;
        }
    }

    protected Building(string address, int floors, double area)
    {
        if (floors <= 0)
            throw new ArgumentException("Этажность должна быть положительной");
        Address = address;
        _floors = floors;
        Area = area;
    }
    public abstract string GetPurpose();
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Тип: {GetType().Name}");
        Console.WriteLine($"Назначение: {GetPurpose()}");
        Console.WriteLine($"Адрес: {Address}");
        Console.WriteLine($"Этажность: {Floors}");
        Console.WriteLine($"Площадь: {Area:F1} кв. м");
    }
}
public class House : Building
{
    private int _apartmentsCount;

    public int ApartmentsCount
    {
        get { return _apartmentsCount; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Количество квартир должно быть положительным");
            _apartmentsCount = value;
        }
    }
    public House(string address, int floors, double area, int apartmentsCount)
        : base(address, floors, area)
    {
        ApartmentsCount = apartmentsCount;
    }
    public override string GetPurpose()
    {
        return "Жилое здание для проживания людей";
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Количество квартир: {ApartmentsCount}");
        Console.WriteLine($"Квартир на этаж: {(double)ApartmentsCount / Floors:F1}");
    }
}
public class School : Building
{
    private int _classesCount;
    private int _studentsCount;

    public int ClassesCount
    {
        get { return _classesCount; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Количество классов должно быть положительным");
            _classesCount = value;
        }
    }
    public int StudentsCount
    {
        get { return _studentsCount; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Количество учеников не может быть отрицательным");
            _studentsCount = value;
        }
    }
    public School(string address, int floors, double area, int classesCount, int studentsCount)
        : base(address, floors, area)
    {
        ClassesCount = classesCount;
        StudentsCount = studentsCount;
    }
    public override string GetPurpose()
    {
        return "Образовательное учреждение для обучения детей";
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Количество классов: {ClassesCount}");
        Console.WriteLine($"Количество учеников: {StudentsCount}");
        Console.WriteLine($"Учеников в классе (в среднем): {(double)StudentsCount / ClassesCount:F1}");
    }
}
public class Hospital : Building
{
    private int _bedsCount;
    private int _departmentsCount;

    public int BedsCount
    {
        get { return _bedsCount; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Количество коек должно быть положительным");
            _bedsCount = value;
        }
    }
    public int DepartmentsCount
    {
        get { return _departmentsCount; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Количество отделений должно быть положительным");
            _departmentsCount = value;
        }
    }
    public Hospital(string address, int floors, double area, int bedsCount, int departmentsCount)
        : base(address, floors, area)
    {
        BedsCount = bedsCount;
        DepartmentsCount = departmentsCount;
    }
    public override string GetPurpose()
    {
        return "Медицинское учреждение для лечения пациентов";
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Количество коек: {BedsCount}");
        Console.WriteLine($"Количество отделений: {DepartmentsCount}");
    }
}
class Program
{
    static void Main()
    {
        List<Building> buildings = new List<Building>
        {
            new House("ул. Ленина, 10", 9, 5400.5, 72),
            new School("ул. Школьная, 3", 3, 4200, 24, 560),
            new Hospital("пр. Мира, 25", 5, 8300.75, 250, 12),
            new House("ул. Садовая, 7", 5, 2500, 40)
        };

        Console.WriteLine("\n\nИНФОРМАЦИЯ О ЗДАНИЯХ\n");
        double totalArea = 0;
        foreach (Building b in buildings)   
        {
            b.DisplayInfo();
            Console.WriteLine();
            totalArea += b.Area;
        }

        Console.WriteLine($"Общая площадь всех зданий: {totalArea:F2} кв. м\n");
        foreach (Building b in buildings)
        {
            if (b is School school)
                Console.WriteLine($"Найдена школа по адресу {school.Address}, классов: {school.ClassesCount}");
        }
        Console.WriteLine("\nИнкапсуляция\n");
        House house = new House("ул. Новая, 1", 12, 7000, 96);
        //house.Floors = 15;
        Console.WriteLine($"Этажность дома: {house.Floors} (изменить нельзя)");
        house.Area = 7200;     
        Console.WriteLine($"Новая площадь: {house.Area}");
        try
        {
            house.Area = -100;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            School bad = new School("ул. Тестовая, 5", 0, 1000, 10, 200);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Hospital bad = new Hospital("", 3, 2000, 100, 5);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}