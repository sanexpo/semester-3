using System;
class BankAccount
{
    public string AccountNumber { get; set; }
    public string OwnerName { get; set; }
    public decimal Balance { get; set; }
    public BankAccount(string accountNumber, string ownerName, decimal balance = 0)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = balance;
    }
    public virtual bool Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма пополнения должна быть положительной.");
            return false;
        }
        Balance += amount;
        Console.WriteLine($"Пополнение на {amount} руб. выполнено.");
        return true;
    }
    public virtual bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма снятия должна быть положительной.");
            return false;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Ошибка: недостаточно средств.");
            return false;
        }
        Balance -= amount;
        Console.WriteLine($"Снятие {amount} руб. выполнено.");
        return true;
    }
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Счёт №{AccountNumber}, владелец: {OwnerName}, баланс: {Balance:F2} руб.");
    }
}
class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; set; } 

    public SavingsAccount(string accountNumber, string ownerName, decimal balance, decimal interestRate)
        : base(accountNumber, ownerName, balance)
    {
        InterestRate = interestRate;
    }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма снятия должна быть положительной.");
            return false;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Ошибка: на сберегательном счёте нельзя уйти в минус.");
            return false;
        }
        Balance -= amount;
        Console.WriteLine($"Снятие {amount} руб. выполнено.");
        return true;
    }
    public void ApplyInterest()
    {
        if (Balance <= 0)
        {
            Console.WriteLine("Проценты не начислены: нет остатка.");
            return;
        }
        decimal interest = Balance * InterestRate / 100;
        Balance += interest;
        Console.WriteLine($"Начислены проценты ({InterestRate}%): {interest:F2} руб.");
    }
    public override void DisplayInfo()
    {
        Console.Write("[Сберегательный] ");
        base.DisplayInfo();
        Console.WriteLine($"   Процентная ставка: {InterestRate}%");
    }
}
class CheckingAccount : BankAccount
{
    private const decimal OverdraftLimit = 1000m;
    private const decimal OverdraftFee = 50m;
    public CheckingAccount(string accountNumber, string ownerName, decimal balance)
        : base(accountNumber, ownerName, balance) { }
    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма снятия должна быть положительной.");
            return false;
        }
        decimal newBalance = Balance - amount;
        decimal fee = 0;
        if (newBalance < 0)
        {
            fee = OverdraftFee;
            newBalance -= fee;
        }
        if (newBalance < -OverdraftLimit)
        {
            Console.WriteLine($"Ошибка: превышен лимит овердрафта ({OverdraftLimit} руб.).");
            return false;
        }
        Balance = newBalance;
        Console.WriteLine($"Снятие {amount} руб. выполнено.");
        if (fee > 0)
            Console.WriteLine($"Счёт ушёл в минус, списана комиссия {fee} руб.");
        return true;
    }

    public override void DisplayInfo()
    {
        Console.Write("[Расчётный] ");
        base.DisplayInfo();
        Console.WriteLine($"   Лимит: {OverdraftLimit} руб., комиссия: {OverdraftFee} руб.");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Создание счетов");
        SavingsAccount savings = new SavingsAccount("S-001", "Иван Петров", 10000m, 5m);
        CheckingAccount checking = new CheckingAccount("C-001", "Анна Сидорова", 500m);
        savings.DisplayInfo();
        checking.DisplayInfo();

        Console.WriteLine("\nСберегательный счёт");
        savings.Deposit(2000m);            
        savings.Withdraw(3000m);           
        savings.Withdraw(20000m);          
        savings.ApplyInterest();           
        savings.DisplayInfo();

        Console.WriteLine("\nРасчётный счёт");
        checking.Withdraw(200m);           
        checking.Withdraw(800m);           
        checking.DisplayInfo();
        checking.Withdraw(500m);           
        checking.Deposit(1000m);           
        checking.DisplayInfo();

        Console.WriteLine("\nПолиморфизм: массив BankAccount");
        BankAccount[] accounts =
        {
            new BankAccount("B-001", "Пётр Иванов", 1000m),
            new SavingsAccount("S-002", "Мария Орлова", 5000m, 4m),
            new CheckingAccount("C-002", "Олег Смирнов", 100m)
        };

        foreach (BankAccount acc in accounts)
        {
            Console.WriteLine($"\n{acc.GetType().Name}");
            acc.Withdraw(1200m); 
            acc.DisplayInfo();

            if (acc is SavingsAccount sa)
                sa.ApplyInterest();
        }
    }
}