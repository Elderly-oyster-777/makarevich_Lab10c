using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class Task6_University
{
    static async Task LoadStudentsAsync()
    {
        await Task.Delay(2000);
    }

    public static async Task Run()
    {
        await LoadStudentsAsync();

        List<IPerson> people = new List<IPerson>();
        people.Add(new StudentTask { Name = "Иван", Age = 20 });
        people.Add(new TeacherTask { Name = "Пётр", Department = "Информатика" });
        people.Add(new StudentTask { Name = "Мария", Age = 22 });
        people.Add(new TeacherTask { Name = "Анна", Department = "Математика" });

        var olderStudents = people.OfType<StudentTask>().Where(s => s.Age > 20);
        Console.WriteLine("Студенты старше 20 лет:");
        foreach (var student in olderStudents)
        {
            student.GetDescription();
        }

        var teachers = people.OfType<TeacherTask>().Where(t => t.Department == "Информатика");
        Console.WriteLine("\nУчителя с кафедры 'Информатика':");
        foreach (var teacher in teachers)
        {
            teacher.GetDescription();
        }

        Console.WriteLine("\nВсе люди отсортированные по имени:");
        var sorted = people.OrderBy(p =>
        {
            if (p is StudentTask student) return student.Name;
            if (p is TeacherTask teacher) return teacher.Name;
            return "";
        });

        foreach (var person in sorted)
        {
            person.GetDescription();
        }
    }
}
