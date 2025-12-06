using System;

class Person
{
    public string Name { get; set; }

    public virtual void SayHello()
    {
        Console.WriteLine($"Привет, меня зовут {Name}!");
    }
}
