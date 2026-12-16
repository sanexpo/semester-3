/*
В каждом варианте необходимо создать консольное приложение и 
реализовать запросы с использованием LINQ (разрешается как синтаксис запросов, так и синтаксис методов). 
Источник данных (коллекция объектов) должен быть создан программно и содержать не менее 10 записей.
1. Создайте коллекцию строк. Найдите самое длинное слово в коллекции. 
Если таких несколько, верните первое из них. 
2. Из той же коллекции создайте словарь (Dictionary), где ключом является слово, 
а значением — количество его вхождений в коллекцию.
*/
class Programm
{
    static void Main()
    {
        List<string> words = new List<string>()
        {
            "один", "два", "три", "четыре", "один", "пять", "один", "два", "четыре", "шесть"
        };
        string longest = words.OrderByDescending(w => w.Length).First();
        Console.WriteLine($"Самое длинное слово: {longest}");
        Dictionary<string, int> counts = words.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
        Console.WriteLine("Количество вхождений:");
        foreach (var pair in counts)
            Console.WriteLine($"{pair.Key} — {pair.Value}");
    }
}