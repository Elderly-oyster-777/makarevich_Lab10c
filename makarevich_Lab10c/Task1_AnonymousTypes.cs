using System;
using System.Collections.Generic;

class Task1_AnonymousTypes
{
    public static void Run()
    {
        var student = new { Name = "Иван", Age = 20, Group = "ИСП-21" };
        Console.WriteLine(student.Name);
        Console.WriteLine(student.Age);
        Console.WriteLine(student.Group);

        var students = new[]
        {
            new { Name = "Анна", Age = 19, Group = "ИСП-21" },
            new { Name = "Пётр", Age = 21, Group = "ИСП-22" },
            new { Name = "Мария", Age = 20, Group = "ИСП-21" },
            new { Name = "Алексей", Age = 22, Group = "ИСП-23" },
            new { Name = "Елена", Age = 19, Group = "ИСП-22" }
        };

        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name} {s.Age} {s.Group}");
        }
    }
}
