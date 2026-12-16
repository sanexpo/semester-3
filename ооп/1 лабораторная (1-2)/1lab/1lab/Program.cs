using System;
using System.Text;
using System.Linq;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            //1 a)
            Console.Write("Введите bool: ");
            bool Bool = Convert.ToBoolean(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Bool}");

            Console.Write("Введите byte: ");
            byte Byte = Convert.ToByte(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Byte}");

            Console.Write("Введите sbyte: ");
            sbyte SByte = Convert.ToSByte(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {SByte}");

            Console.Write("Введите short: ");
            short Short = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Short}");

            Console.Write("Введите ushort: ");
            ushort UShort = Convert.ToUInt16(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {UShort}");

            Console.Write("Введите int: ");
            int Int = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Int}");

            Console.Write("Введите uint: ");
            uint UInt = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {UInt}");

            Console.Write("Введите long: ");
            long Long = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Long}");

            Console.Write("Введите ulong: ");
            ulong ULong = Convert.ToUInt64(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {ULong}");

            Console.Write("Введите float: ");
            float Float = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Float}");

            Console.Write("Введите double: ");
            double Double = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Double}");

            Console.Write("Введите decimal: ");
            decimal Decimal = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Decimal}");

            Console.Write("Введите char: ");
            char Char = Convert.ToChar(Console.ReadLine());
            Console.WriteLine($"Вы ввели: {Char}");

            Console.Write("Введите string: ");
            string String = Console.ReadLine();
            Console.WriteLine($"Вы ввели: {String}");

            Console.Write("Введите object: ");
            object Object = Console.ReadLine();
            Console.WriteLine($"Вы ввели: {Object}");
            //1 b)
            // Неявное
            int x = 10;
            long y = x;       
            float f = x;        
            double dd = f;       
            char ch = 'a';
            int chToInt = ch;    
            long l1 = 1000;
            double d1 = l1;      

            // Явное
            double pi = 3.99;
            int piInt = (int)pi;      
            long big = 123456789012;
            int bigInt = (int)big;     
            int num = 65;
            char c1 = (char)num;      

            //1 c)
            int number = 42;
            object boxed = number;        
            int unboxed = (int)boxed;     
            Console.WriteLine(unboxed);

            //1 d)
            var value = 25;          
            var name = "Иван";    
            var price = 9.99;
            Console.WriteLine(value.GetType());   
            Console.WriteLine(name.GetType());  
            Console.WriteLine(price.GetType()); 

            //1 e)
            int? nullableInt = null;
            Console.WriteLine(nullableInt.HasValue);

            //1 f)
            /*
            var value = 5;      
            value = "строка";   
            */

            //2 a)
            string a1 = "Hello";
            string a2 = "Hello";
            string a3 = "World";
            string a4 = "hello";

            Console.WriteLine(a1 == a2);   
            Console.WriteLine(a1 == a3);  
            Console.WriteLine(a1 == a4);  
            Console.WriteLine(a3 == a4); 
            Console.WriteLine(a2 == a4); 

            //2 b)
            string str1 = "Hello";
            string str2 = "World";
            string str3 = "Alexandr";

            string concat = str1 + " " + str2;       
            Console.WriteLine(concat);

            string copy = str1;   
            Console.WriteLine(copy);

            string sub = str3.Substring(3, 4);  
            Console.WriteLine(sub);

            string[] words = str3.Split(' ');
            foreach (var w in words) Console.WriteLine(w);

            string inserted = str1.Insert(5, "!!!");
            Console.WriteLine(inserted);

            string removed = str3.Remove(0, 3);  
            Console.WriteLine(removed);

            int age = 20;
            string interpolated = $"Строка str1: {str1}, длина: {str1.Length}, возраст: {age}";
            Console.WriteLine(interpolated);

            //2c
            string emptyString = string.Empty;            
            string nullString = null;
            string normalString = "Привет";

            Console.WriteLine(string.IsNullOrEmpty(emptyString));  
            Console.WriteLine(string.IsNullOrEmpty(nullString));   
            Console.WriteLine(string.IsNullOrEmpty(normalString)); 

            //2d
            StringBuilder sb = new StringBuilder("Hello");
            Console.WriteLine($"Исходная строка: {sb}");
            sb.Remove(0, 3);
            Console.WriteLine($"Строка после удаления: {sb}");
            sb.Insert(0, "Hel");
            Console.WriteLine($"Строка с добавлением в начало: {sb}");
            sb.Append(" World!");
            Console.WriteLine($"Строка с добавлением в конец: {sb}");

            //3a
            int[,] matrix =
            {
                {1, 2, 3, 4},
                {5, 6, 7, 8},
                {9, 10, 11, 12},
                {13, 14, 15, 16}
            };
            int rows = matrix.GetLength(0);
            int col = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < col; j++)
                    Console.Write($"{matrix[i, j]} ");
                Console.WriteLine();
            }

            //3b
            string[] fruit = { "яблоко", "банан", "киви", "груша" };
            Console.WriteLine($"Размер массива: {fruit.Length}");
            for (int i = 0; i < fruit.Length; i++)
                Console.Write($"{fruit[i]} ");
            Console.WriteLine();
            Console.Write("Введите номер элемента для замены: ");
            int replace_number = Convert.ToInt32(Console.ReadLine());
            if (replace_number < 1 || replace_number > fruit.Length)
                Console.WriteLine("Неверный номер элемента");
            else
            {
                Console.Write("Введите элемент для замены: ");
                string replace_str = Console.ReadLine();
                fruit[replace_number - 1] = replace_str;
            }
            for (int i = 0; i < fruit.Length; i++)
                Console.Write($"{fruit[i]} ");
            Console.WriteLine();
   
            //3c
            double[][] dArray = new double[3][];
            dArray[0] = new double[2];
            dArray[1] = new double[3];
            dArray[2] = new double[4];
            for (int i = 0; i < dArray.Length; i++)
            {
                Console.WriteLine($"Введите {dArray[i].Length} элементов для строки {i}");
                for (int j = 0; j < dArray[i].Length; j++)
                {
                    dArray[i][j] = Convert.ToDouble(Console.ReadLine());
                }
            }
            for (int i = 0; i < dArray.Length; i++)
            {
                for (int j = 0; j < dArray[i].Length; j++)
                {
                    Console.Write($"{dArray[i][j]} ");
                }
                Console.WriteLine();
            }
            
            //3d
            var nt_string = "Hello";
            var ntn_array = new[] { 1, 2, 3, 4, 5, 6 };
            Console.WriteLine($"Строка: {nt_string}");
            Console.Write("Массив: ");
            for (int i = 0; i < ntn_array.Length; i++)
            {
                Console.Write(ntn_array[i] + " ");
            }
            Console.WriteLine();

            //4a-b
            (int id, string name, char role, string telepfone, ulong v) user = ( 5, "Alex", 'a', "+375 29 ...", 44265376817UL);
            Console.WriteLine($"{user}");
            Console.WriteLine($"{user.id}");
            Console.WriteLine($"{user.role}");
            Console.WriteLine($"{user.Item4}");

            //4c
            (int id1, string name1, char role1, string phone1, ulong v1) = user;
            Console.WriteLine($"Способ 1: {id1}, {name1}");
            var (id2, name2, role2, _, _) = user;
            Console.WriteLine($"Способ 2: {name2}, {role2}");

            //4d
            (int id, string name, char role, string telephone, ulong v) user2 = (5, "Alex", 'a', "+375 29 ...", 44265376817UL);
            (int id, string name, char role, string telephone, ulong v) user3 = (10, "Bob", 'u', "+375 29 ...", 99999999999UL);
            Console.WriteLine($"user == user2: {user == user2}"); 
            Console.WriteLine($"user == user3: {user == user3}"); 
            Console.WriteLine($"user != user3: {user != user3}");

            //5
            int[] numbers = {12, 5, 42, 8, 57, 19};
            string text = "Привет";
            (int max, int min, int sum, char firstChar) GetArrayStats(int[] arr, string str)
            {
                int minVal = 999999;
                int maxVal = -999999;
                int sumVal = 0;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] < minVal) minVal = arr[i];
                    if (arr[i] > maxVal) maxVal = arr[i];
                    sumVal += arr[i];
                }
                char firstLetter = str[0];
                return (maxVal, minVal, sumVal, firstLetter);
            }

            var result = GetArrayStats(numbers, text);
            Console.WriteLine($"Максимальный элемент: {result.max}");
            Console.WriteLine($"Минимальный элемент: {result.min}");
            Console.WriteLine($"Сумма элементов: {result.sum}");
            Console.WriteLine($"Первая буква строки: {result.firstChar}");

            //6
            int CheckedFunction()
            {
                checked
                {
                    int max = int.MaxValue; 
                    max++;
                    return max;
                }
            }
            int UncheckedFunction()
            {
                unchecked
                {
                    int max = int.MaxValue; 
                                            
                    max++;
                    return max;
                }

            }
            Console.WriteLine("\nUncheckedFunction");
            try
            {
                int uncheckedResult = UncheckedFunction();
                Console.WriteLine($"Результат unchecked: {uncheckedResult}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Исключение: {ex.Message}");
            }
            Console.WriteLine("CheckedFunction");
            try
            {
                int checkedResult = CheckedFunction();
                Console.WriteLine($"Результат checked: {checkedResult}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Перехвачено исключение OverflowException: {ex.Message}");
            }
        }
    }
}