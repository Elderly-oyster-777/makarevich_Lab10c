using System;
using System.Collections.Generic;

class Task3_Interfaces
{
    public static void Run()
    {
        List<IPrintable> printables = new List<IPrintable>();
        printables.Add(new BookTask());
        printables.Add(new MagazineTask());

        foreach (var printable in printables)
        {
            printable.PrintInfo();
        }
    }
}
