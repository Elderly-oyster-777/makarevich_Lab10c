// StudentTask.cs
using System;

public class StudentTask : IPerson
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void GetDescription()
    {
        Console.WriteLine($"Студент: {Name}, возраст: {Age}");
    }
}
