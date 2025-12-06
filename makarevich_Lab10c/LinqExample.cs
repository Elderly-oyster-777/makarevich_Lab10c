using System;
using System.Collections.Generic;
using System.Linq;

class LinqExample
{
    public static void Run()
    {
        List<int> numbers = new List<int> { 5, 2, 9, 4, 7, 3, 8, 23, 45, 12, 34, 13, 98, 67, 56, 99 };

        var result = numbers
            .Where(n => n % 2 == 0)
            .Select(n => n * 10)
            .OrderByDescending(n => n);

        Console.WriteLine("Результат (с LINQ):");
        foreach (var num in result)
        {
            Console.WriteLine(num);
        }

        List<string> names = new List<string> { "Анна", "Иван", "Мария", "Пётр" };
        var longNames = names.Where(name => name.Length > 4);

        foreach (var name in longNames)
        {
            Console.WriteLine(name);
        }

        List<int> nums = new List<int> { 10, 5, 20, 3 };
        int linqMin = nums.Min();
        Console.WriteLine($"Минимальное число: {linqMin}");
    }
}
