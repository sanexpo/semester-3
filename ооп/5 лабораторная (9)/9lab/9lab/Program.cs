/*
1. Напишите программу, которая выполняет арифметические операции 
над двумя числами. Используйте switch для выбора операции. 
Обработайте исключение при неизвестной операции.
2. Создайте собственное исключение InvalidPhoneNumberException. 
Напишите метод ValidatePhone, который проверяет, 
что номер содержит только цифры и имеет определенную длину.
*/
class InvalidPhoneNumberException : Exception
{
    public InvalidPhoneNumberException() :base() { }
    public InvalidPhoneNumberException(string message) : base(message) { }
    public InvalidPhoneNumberException(string message, Exception inner) : base(message, inner) { } 
    public string Phone { get; set; }
}
class Program
{
    static void ValidatePhone(string phone)
    {
        if (string.IsNullOrEmpty(phone))
        {
            InvalidPhoneNumberException ex = new InvalidPhoneNumberException("Номер телефона не может быть пустым");
            ex.Phone = phone;
            throw ex;
        }
        if (phone.Length != 11)
        {
            InvalidPhoneNumberException ex = new InvalidPhoneNumberException("Номер должен содержать 11 цифр");
            ex.Phone = phone;
            throw ex;
        }
        foreach (char c in phone)
        {
            if (c < '0' || c > '9')
            {
                InvalidPhoneNumberException ex = new InvalidPhoneNumberException("Номер должен содержать только цифры");
                ex.Phone = phone;
                throw ex;
            }
        }
    }
    static void Main()
    {
        Console.WriteLine("Задание 1");
        Console.Write("Введите a:");
        string inputa = Console.ReadLine();
        Console.Write("Введите b:");
        string inputb = Console.ReadLine();
        int a = int.Parse(inputa), b = int.Parse(inputb);
        Console.Write("Выберите операцию (1 -- +, 2 -- -, 3 -- *, 4 -- /) : ");
        string inputoper = Console.ReadLine();
        int oper = int.Parse(inputoper);
        try
        {
            switch (oper)
            {
                case 1:
                    {
                        Console.WriteLine($"{a} + {b} = {a + b}");
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine($"{a} - {b} = {a - b}");
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine($"{a} * {b} = {a * b}");
                        break;
                    }
                case 4:
                    {
                        try
                        {
                            Console.WriteLine($"{a}  {b} = {a / b}");
                        }
                        catch (DivideByZeroException ex)
                        {
                            Console.WriteLine("Ошибка: деление на ноль!");
                            Console.WriteLine("Попробуйте снова.\n");
                        }

                        break;
                    }
                default:
                    {
                        throw new InvalidOperationException($"Неизвестная операция: {oper}");
                    }
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nЗадание 2");
        string[] phones = { "89161234567", "8916123", "8916abc4567" };
        foreach (string phone in phones)
        {
            try
            {
                Console.WriteLine($"Проверка номера: \"{phone}\"");
                ValidatePhone(phone);
                Console.WriteLine("Номер корректен\n");
            }
            catch (InvalidPhoneNumberException ex)
            {
                Console.WriteLine($"Перехвачено исключение: {ex.Message}");
                Console.WriteLine($"Некорректный номер: \"{ex.Phone}\"\n");
            }
        }
    }
}