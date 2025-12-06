using System;
using System.Threading.Tasks;

class DinnerExample
{
    public static async Task<string> MakeSoupAsync()
    {
        Console.WriteLine("Начали варить суп...");
        await Task.Delay(3000);
        return "Суп";
    }

    public static async Task<string> MakeSaladAsync()
    {
        Console.WriteLine("Начали резать салат...");
        await Task.Delay(1000);
        return "Салат";
    }

    public static async Task CookDinnerAsync()
    {
        Task<string> soupTask = MakeSoupAsync();
        Task<string> saladTask = MakeSaladAsync();
        string soup = await soupTask;
        string salad = await saladTask;
        Console.WriteLine($"Готово: {soup} и {salad}");
    }

    public static async Task Run()
    {
        Console.WriteLine("Начинаем готовить ужин...");
        await CookDinnerAsync();
        Console.WriteLine("Ужин готов!");
    }
}
