/*
1. Создайте асинхронный метод, который вычисляет сумму квадратов чисел от 1 до N. 
Запустите для N = 10, 20, 30 параллельно.
2. Выведите результаты по мере завершения (не дожидаясь всех). 
*/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
class Program
{
    static async Task Main()
    {
        Stopwatch timer = Stopwatch.StartNew();
        List<Task<(int N, long Sum)>> tasks = new List<Task<(int N, long Sum)>>
        {
            SumSquaresAsync(10, 1500),
            SumSquaresAsync(20, 1000),
            SumSquaresAsync(30, 500)
        };
        while (tasks.Count > 0)
        {
            Task<(int N, long Sum)> completed = await Task.WhenAny(tasks);
            (int n, long sum) = await completed;
            Console.WriteLine($"N = {n}, сумма квадратов = {sum} " + $"(через {timer.ElapsedMilliseconds} мс)");
            tasks.Remove(completed);
        }
    }
    static async Task<(int N, long Sum)> SumSquaresAsync(int n, int delayMs)
    {
        await Task.Delay(delayMs);
        long sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += (long)i * i;
        }
        return (n, sum);
    }
}