using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        var student = new { Name = "Иван", Age = 20, Group = "ИСП-21" };
        Console.WriteLine(student.Name);
        Console.WriteLine(student.Age);
        Console.WriteLine(student.Group);

        var products = new[]
        {
            new { Name = "Молоко", Price = 59.99, Category = "Продукты" },
            new { Name = "Ноутбук", Price = 49990.00, Category = "Электроника" },
            new { Name = "Щётка для зубов", Price = 120.50, Category = "Гигиена" }
        };

        Console.WriteLine("Список товаров:");
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} ({product.Category}) - {product.Price} руб.");
        }

        Student student1 = new Student();
        student1.Name = "Денис";
        student1.University = "ВФ ВолГУ";
        student1.SayHello();
        Console.WriteLine($"Учится в: {student1.University}");

        Person student2 = new Person();
        student2.Name = "Денис";
        student2.SayHello();

        Dog dog = new Dog { Name = "Бобик" };
        Cat cat = new Cat { Name = "Мурка" };
        dog.Info();
        dog.MakeSound();
        cat.Info();
        cat.MakeSound();

        Animal[] animals = {
            new Dog { Name = "Бобик" },
            new Cat { Name = "Мурка" }
        };

        foreach (var animal in animals)
        {
            animal.Info();
            animal.MakeSound();
        }
    }
}



