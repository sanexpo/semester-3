/*
1. Дан массив целых чисел. Используя лямбда-выражение с Array.FindAll, 
найдите все числа, которые являются квадратами целых чисел (1, 4, 9, 16...). 
Используя Array.ConvertAll, замените их на их квадратные корни. Выведите результаты.
2. Создайте Action<int, int> для вывода всех чисел в заданном диапазоне. 
Примените её для вывода чисел от 1 до 20. 
*/
class Program
{
    static void Main()
    {
        int[] numbers = new int[100];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = i + 1;
        }
        Console.WriteLine("Исходный массив: ");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"{numbers[i]} ");
        }
        int[] squareNumbers = Array.FindAll(numbers, x => Math.Sqrt(x) % 1 == 0);
        Console.WriteLine("\nМассив квадратов целых чисел: ");
        for (int i = 0; i < squareNumbers.Length; i++)
        {
            Console.Write($"{squareNumbers[i]} ");
        }
        int[] squareSquare = Array.ConvertAll(squareNumbers, x => x * x);
        Console.WriteLine("\nМассив квадратов квадратов: ");
        for (int i = 0; i < squareSquare.Length; i++)
        {
            Console.Write($"{squareSquare[i]} ");
        }
        Console.WriteLine("\nЧисла в диапозоне 1-20: ");
        Action<int, int> printRange = (start, end) =>
        {
            for (int i = start; i <= end; i++)
                Console.Write($"{i} ");
            Console.WriteLine();
        };
        printRange(1, 20);
    }
}