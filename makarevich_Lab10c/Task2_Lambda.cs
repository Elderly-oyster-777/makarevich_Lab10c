using System;
using System.Collections.Generic;

class Task2_Lambda
{
    public static void Run()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

        List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
        List<int> multiplesOfThree = numbers.FindAll(n => n % 3 == 0);

        foreach (var num in evenNumbers)
        {
            Console.WriteLine(num);
        }

        foreach (var num in multiplesOfThree)
        {
            Console.WriteLine(num);
        }
    }
}
