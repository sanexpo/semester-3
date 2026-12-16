/*
1. Создайте массив из 12 миллионов случайных чисел. 
Используя Parallel.For, найдите среднее арифметическое всех элементов. 
Сравните с последовательным вычислением.
2. Реализуйте параллельный подсчет суммы цифр для каждого числа в массиве 
(например, для числа 123 сумма цифр = 6). Выведите общее время выполнения 
*/
using System;
using System.Diagnostics;
using System.Threading.Tasks;
class Program
{
    static void Main()
    {
        const int size = 12_000_000;
        int[] numbers = new int[size];
        Random random = new Random(42);
        for (int i = 0; i < size; i++)
        {
            numbers[i] = random.Next(0, 1_000_000);
        }
        long sequentialSum = 0;
        Stopwatch timer = Stopwatch.StartNew();
        for (int i = 0; i < size; i++)
        {
            sequentialSum += numbers[i];
        }
        double sequentialAverage = (double)sequentialSum / size;
        timer.Stop();
        double sequentialTime = timer.Elapsed.TotalMilliseconds;
        long parallelSum = 0;
        object locker = new object();
        timer.Restart();
        Parallel.For(0, size,
            () => 0L,
            (i, state, localSum) => localSum + numbers[i],
            localSum =>
            {
                lock (locker)
                {
                    parallelSum += localSum;
                }
            });
        double parallelAverage = (double)parallelSum / size;
        timer.Stop();
        double parallelTime = timer.Elapsed.TotalMilliseconds;
        Console.WriteLine("Задание 1. Среднее арифметическое");
        Console.WriteLine($"Последовательно: {sequentialAverage:F6}, {sequentialTime:F2} мс");
        Console.WriteLine($"Параллельно:     {parallelAverage:F6}, {parallelTime:F2} мс");
        Console.WriteLine($"Результаты совпадают: {sequentialSum == parallelSum}");
        Console.WriteLine($"Отношение времени: {sequentialTime / parallelTime:F2}x");

        int[] digitSums = new int[size];
        timer.Restart();
        Parallel.For(0, size, i =>
        {
            digitSums[i] = SumDigits(numbers[i]);
        });
        timer.Stop();
        Console.WriteLine("\nЗадание 2. Суммы цифр");
        Console.WriteLine($"Общее время подсчёта: {timer.Elapsed.TotalMilliseconds:F2} мс");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"{numbers[i]} → {digitSums[i]}");
        }
    }

    static int SumDigits(int number)
    {
        int sum = 0;
        while (number > 0)
        {
            sum += number % 10;
            number /= 10;
        }
        return sum;
    }
}