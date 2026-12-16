/*
1. Создайте программу, которая объединяет содержимое нескольких 
текстовых файлов в один большой файл.
2. Напишите программу, которая выводит список всех дисков на 
компьютере и информацию о свободном месте. 
*/
class Program
{
    static void Main()
    {
        string fileName1 = "file1.txt";
        string fileName2 = "file2.txt";
        string[] readLines1 = File.ReadAllLines(fileName1);
        string[] readLines2 = File.ReadAllLines(fileName2);
        string fileName3 = "file3.txt";
        if (File.Exists(fileName3))
        {
            Console.WriteLine($"Файл {fileName3} уже существует. Удаляем его.");
            File.Delete(fileName3);
        }
        File.WriteAllLines(fileName3, readLines1);
        File.AppendAllLines(fileName3, readLines2);

        DriveInfo[] drives = DriveInfo.GetDrives();
        foreach (DriveInfo drive in drives)
        {
            Console.WriteLine($"Диск {drive.Name}");
            if (drive.IsReady)
            {
                double freeSpace = drive.TotalFreeSpace / (1024.0 * 1024 * 1024);
                Console.WriteLine($"  Свободно: {freeSpace:F2} ГиБ");
            }
            else
            {
                Console.WriteLine("  Диск не готов.");
            }
        }
    }
}