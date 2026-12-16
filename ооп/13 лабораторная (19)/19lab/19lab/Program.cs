/*
1. Создайте программу, имитирующую загрузку файлов. 
Несколько потоков одновременно "загружают" файлы разного 
размера. Выводите прогресс каждого потока.
2. Создайте программу, которая запускает поток и проверяет его
состояние (IsAlive, ThreadState) в главном потоке. 
*/
using System;
using System.Threading;
class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1. Имитация загрузки файлов");
        RunDownloads();
        Console.WriteLine();
        Console.WriteLine("Задание 2. Проверка состояния потока");
        CheckThreadState();
    }
    static void RunDownloads()
    {
        Thread[] downloads =
        {
            new Thread(() => DownloadFile("report.pdf", 900)) { Name = "Поток 1" },
            new Thread(() => DownloadFile("photo.jpg", 1500)) { Name = "Поток 2" },
            new Thread(() => DownloadFile("video.mp4", 2250)) { Name = "Поток 3" }
        };
        foreach (Thread download in downloads)
        {
            download.Start();
        }
        foreach (Thread download in downloads)
        {
            download.Join();
        }
        Console.WriteLine("Все файлы загружены.");
    }
    static void DownloadFile(string fileName, int fileSize)
    {
        const int chunkSize = 250;
        int loaded = 0;
        while (loaded < fileSize)
        {
            Thread.Sleep(200);
            loaded = Math.Min(loaded + chunkSize, fileSize);
            int progress = loaded * 100 / fileSize;
            Console.WriteLine($"{Thread.CurrentThread.Name} — {fileName}: {loaded}/{fileSize} КБ ({progress}%)");
        }
    }
    static void CheckThreadState()
    {
        Thread worker = new Thread(DoWork);
        PrintState("До запуска", worker);
        worker.Start();
        while (!worker.Join(250))
        {
            PrintState("Во время работы", worker);
        }
        PrintState("После завершения", worker);
    }
    static void DoWork()
    {
        Thread.Sleep(1000);
    }
    static void PrintState(string stage, Thread worker)
    {
        Console.WriteLine($"{stage}: IsAlive = {worker.IsAlive}, ThreadState = {worker.ThreadState}");
    }
}