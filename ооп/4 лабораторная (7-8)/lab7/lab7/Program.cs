/*1.Создайте интерфейс ITransform с методом Transform(string text). 
 * Реализуйте его в классах UpperCaseTransform и LowerCaseTransform. Продемонстрируйте работу.
2. Создайте интерфейс IChainable, позволяющий объединять трансформации. 
Реализуйте метод Chain(ITransform next).
*/
using System;
interface ITransform
{
    string Transform(string text);
}
interface IChainable
{
    ITransform Chain(ITransform next);
}
class UpperCaseTransform : ITransform, IChainable
{
    private ITransform _next;
    public string Transform(string text)
    {
        string result = text.ToUpper();
        if (_next != null)
        {
            result = _next.Transform(result);
        }
        return result;
    }
    public ITransform Chain(ITransform next)
    {
        _next = next;
        return _next;
    }
}
class LowerCaseTransform : ITransform, IChainable
{
    private ITransform _next;
    public string Transform(string text)
    {
        string result = text.ToLower();
        if (_next != null)
        {
            result = _next.Transform(result);
        }
        return result;
    }
    public ITransform Chain(ITransform next)
    {
        _next = next;
        return _next;
    }
}
class Program
{
    static void Main()
    {
        string text = "Hello World!";
        Console.WriteLine($"Исходный текст: {text}");

        Console.WriteLine("1 задание");
        ITransform upper = new UpperCaseTransform();
        ITransform lower = new LowerCaseTransform();
        Console.WriteLine($"Текст к верхнему регистру: {upper.Transform(text)}");
        Console.WriteLine($"Текст к нижнему регистру: {lower.Transform(text)}");

        Console.WriteLine("2 задание");
        var firstTransform = new UpperCaseTransform();
        var secondTransform = new LowerCaseTransform();
        firstTransform.Chain(secondTransform);
        string chainedResult = firstTransform.Transform(text);
        Console.WriteLine($"Результат применения трансформаций: {chainedResult}");
    }
}