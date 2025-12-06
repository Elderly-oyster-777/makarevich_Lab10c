using System;

class Student : Person
{
    public string University { get; set; }

    public override void SayHello()
    {
        Console.WriteLine($"Привет! Я {Name}, учусь в {University}.");
    }
}
