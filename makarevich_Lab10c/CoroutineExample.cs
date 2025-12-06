using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class CoroutineExample
{
    static IEnumerable<string> WaitCoroutine()
    {
        yield return "Ждём... 1 секунда";
        yield return "Ждём... 2 секунды";
    }

    public static void Run()
    {
        Console.WriteLine("Корутина:");
        foreach (var step in WaitCoroutine())
        {
            Console.WriteLine(step);
            Thread.Sleep(1000);
        }

        Console.WriteLine("Готово!");
    }

    public static async Task RunAsync()
    {
        Console.WriteLine("Асинхронный метод:");
        Console.WriteLine("Ждём... 2 секунды");
        await Task.Delay(2000);
        Console.WriteLine("Готово!");
    }
}
