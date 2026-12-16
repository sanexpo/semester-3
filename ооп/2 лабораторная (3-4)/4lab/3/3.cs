using System;
public class BankAccount
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; private set; }
    public BankAccount(string accountNumber, decimal balance)
    {
        AccountNumber = accountNumber;
        Balance = balance;
    }
    public static BankAccount operator +(BankAccount account, decimal amount)
    {
        return new BankAccount(account.AccountNumber, account.Balance + amount);
    }
    public static BankAccount operator -(BankAccount account, decimal amount)
    {
        decimal newBalance = account.Balance - amount;
        if (newBalance < 0)
            newBalance = 0; 
        return new BankAccount(account.AccountNumber, newBalance);
    }
    public static bool operator >(BankAccount a, BankAccount b)
    { 
        return a.Balance > b.Balance; 
    }
    public static bool operator <(BankAccount a, BankAccount b)
    {
        return a.Balance < b.Balance;
    }
    public static bool operator ==(BankAccount a, BankAccount b)
    {
        return a.AccountNumber == b.AccountNumber;
    }
    public static bool operator !=(BankAccount a, BankAccount b)
    {
        return a.AccountNumber != b.AccountNumber;
    }
    public override string ToString()
    {
        return $"Счет №{AccountNumber}, баланс: {Balance:F2}";
    }
}
public static class IntExtensions
{
    public static string ToWords(this int number)
    {
        string[] words = { "ноль", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять", "десять" };
        if (number >= 0 && number <= 10)
            return words[number];
        return number.ToString();
    }
    public static bool IsFibonacci(this int number)
    {
        if (number < 0) return false;
        int a = 0;
        int b = 1;
        while (a < number)
        {
            int temp = a + b;
            a = b;
            b = temp;
        }
        return a == number;
    }
    public static void GetDivisors(this int number)
    {
        Console.Write($"Делители числа {number}: ");
        for (int i = 1; i <= number; i++)
        {
            if (number % i == 0)
            {
                Console.Write($"{i} ");
            }
        }
        Console.WriteLine();
    }
}
class Program
{
    static void Main()
    {
        BankAccount acc1 = new BankAccount("1001", 1000m);
        BankAccount acc2 = new BankAccount("1002", 500m);
        Console.WriteLine(acc1); 
        Console.WriteLine(acc2);
        acc1 = acc1 + 250m;  
        Console.WriteLine($"После пополнения: {acc1}"); 
        acc1 = acc1 - 100m; 
        Console.WriteLine($"После снятия: {acc1}"); 
        Console.WriteLine($"acc1 > acc2? {acc1 > acc2}"); 
        Console.WriteLine($"acc1 < acc2? {acc1 < acc2}"); 
        BankAccount acc3 = new BankAccount("1001", 9999m); 
        Console.WriteLine($"acc1 == acc3? {acc1 == acc3}");
        Console.WriteLine($"acc1 != acc2? {acc1 != acc2}");

        Console.WriteLine("\n--- Методы расширения ---");

        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"{i} прописью: {i.ToWords()}");

        int[] testNumbers = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 10, 13, 21, 22 };
        foreach (int num in testNumbers)
            Console.WriteLine($"{num} — число Фибоначчи? {num.IsFibonacci()}");

        int value = 36;
        value.GetDivisors();

     }
}
/*
 Создайте класс BankAccount с полями AccountNumber и Balance. 
Перегрузите операторы: + (пополнение счета), - (снятие со счета),
> и < (сравнение балансов), == и != (сравнение по номеру счета).
Реализуйте методы расширения для int: ToWords() 
(число прописью для 1-10), IsFibonacci() 
(проверка на число Фибоначчи), GetDivisors() (делители числа).
*/
//чем методы отличаются от методов расширений