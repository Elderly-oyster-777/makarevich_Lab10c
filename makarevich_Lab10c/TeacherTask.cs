// TeacherTask.cs
using System;

public class TeacherTask : IPerson
{
    public string Name { get; set; }
    public string Department { get; set; }

    public void GetDescription()
    {
        Console.WriteLine($"Преподаватель: {Name}, кафедра: {Department}");
    }
}
