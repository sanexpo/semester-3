/*
1. Создайте Stack<string> для проверки правильности скобок в выражении. 
Реализуйте функцию, которая проверяет, что все скобки закрыты правильно.
2. Создайте Dictionary<string, int> для хранения результатов голосования. 
Добавьте 5 кандидатов и голоса. Определите победителя. 
*/
using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        string expression = "({[{}]})";
        Stack<string> bracket = new Stack<string>();
        bool not_correct = true;
        for (int i = 0; i < expression.Length; i++)
        {
            if (expression[i] == '(' || expression[i] == '{' || expression[i] == '[')
            {
                bracket.Push(expression[i].ToString());
            }
            else 
            {
                string close_bracket = expression[i].ToString();
                string open_bracket = bracket.Peek();
                if (open_bracket == "{" && close_bracket == "}")
                {
                    bracket.Pop();
                }
                else if (open_bracket == "(" && close_bracket == ")")
                {
                    bracket.Pop();
                }
                else if (open_bracket == "[" && close_bracket == "]")
                {
                    bracket.Pop();
                }
                else
                {
                    not_correct = false;
                }
            }
        }
        if (not_correct)
        {
            Console.WriteLine("Скобки расставлены верно");
        }
        else
        {
            Console.WriteLine("Скобки расставлены не верно");
        }

        Dictionary<string, int> voting = new Dictionary<string, int>();
        voting.Add("Иван Петров", 1157);
        voting.Add("Анна Сидорова", 3034);
        voting.Add("Петр Иванов", 252);
        voting.Add("Елена Смирнова", 5096);
        voting.Add("Дмитрий Козлов", 678);
        Console.WriteLine("Список кандидатов и колличество голосов");
        foreach (KeyValuePair<string, int> vote in voting)
        {
            Console.WriteLine($"{vote.Key}: {vote.Value}");
        }
        string winner_name = null;
        int winner_vote = 0;
        foreach (KeyValuePair<string, int> vote in voting)
        {
            if (winner_vote < vote.Value)
            {
                winner_name = vote.Key;
                winner_vote = vote.Value;
            }
        }
        Console.WriteLine($"Победил(-а) {winner_name} с колличеством голосов: {winner_vote}");
    }
}