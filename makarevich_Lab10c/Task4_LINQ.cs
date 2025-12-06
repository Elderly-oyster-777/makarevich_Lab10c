using System;
using System.Linq;

class Task4_LINQ
{
    public static void Run()
    {
        string[] cities = { "Москва", "Казань", "Краснодар", "Санкт-Петербург", "Калининград" };

        var citiesK = cities.Where(c => c.StartsWith("К"));
        var sortedByLength = citiesK.OrderBy(c => c.Length);
        var longCities = cities.Where(c => c.Length > 6);

        foreach (var city in citiesK)
        {
            Console.WriteLine(city);
        }

        foreach (var city in sortedByLength)
        {
            Console.WriteLine(city);
        }

        foreach (var city in longCities)
        {
            Console.WriteLine(city);
        }
    }
}
