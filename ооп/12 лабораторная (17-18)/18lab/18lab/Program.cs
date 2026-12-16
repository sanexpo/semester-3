/*
1. Создайте класс University с полями: Name, Address, Students 
(список объектов Student). Реализуйте JSON-сериализацию и десериализацию.
2. Используйте вложенные объекты и покажите, как они сериализуются. 
*/
using System.Text.Json;

public class Student
{
    public string Name { get; set; }
    public string Group { get; set; }
    public int[] Grades { get; set; } = Array.Empty<int>();
}
class University
{
    public string Name { get; set; }
    public string Address { get; set; }
    public List<Student> Students { get; set; } = new List<Student>();
}
class Program
{
    static void Main()
    {
        University university = new University()
        {
            Name = "Technological University",
            Address = "Sverdlova 13",
            Students = new List<Student>
            {
                new Student { Name = "Ivan Petrov", Group = "PI-6", Grades = new int[] { 5, 4, 5 } },
                new Student { Name = "Petr Ivanov", Group = "PI-7", Grades = new int[] { 5, 5, 4 } }
            }
        };
        string fileName = "university.json";
        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(university, options);
        File.WriteAllText(fileName, json);
        string jsonFromFile = File.ReadAllText(fileName);
        Console.WriteLine("Содержимое файла:");
        Console.WriteLine(jsonFromFile);
        University loaded = JsonSerializer.Deserialize<University>(jsonFromFile);
        if (loaded == null)
        {
            Console.WriteLine("Не удалось загрузить данные.");
            return;
        }
        Console.WriteLine($"\nУниверситет: {loaded.Name}");
        Console.WriteLine($"Адрес: {loaded.Address}");
        Console.WriteLine("Студенты:");
        foreach (Student student in loaded.Students)
        {
            Console.WriteLine($"{student.Name}, группа {student.Group}, оценки: {string.Join(", ", student.Grades)}");
        }
    }
}