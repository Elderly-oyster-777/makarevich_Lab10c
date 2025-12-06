using System;
using System.Threading.Tasks;

class Task5_Async
{
    static async Task<int> GetDataAsync()
    {
        await Task.Delay(2000);
        return 10;
    }

    public static async Task Run()
    {
        Console.WriteLine("Ждём данные…");
        int result = await GetDataAsync();
        Console.WriteLine("Данные получены!");
        Console.WriteLine(result);
    }
}
