using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] names = { "Tejaswi", "Vyshnavi", "Arjun", "Bhavya", "Chandana" };
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        var students = new[]
        {
            new { Id = 1, Name = "Tejaswi" },
            new { Id = 2, Name = "Vyshnavi" },
            new { Id = 3, Name = "Arjun" }
        };

        var marks = new[]
        {
            new { Id = 1, Score = 95 },
            new { Id = 2, Score = 88 },
            new { Id = 3, Score = 76 }
        };

        var classes = new[]
        {
            new { ClassId = 1, ClassName = "CSE" },
            new { ClassId = 2, ClassName = "IT" }
        };

        var studentsWithClass = new[]
        {
            new { Name = "Tejaswi", ClassId = 1 },
            new { Name = "Vyshnavi", ClassId = 1 },
            new { Name = "Arjun", ClassId = 2 }
        };

        Console.WriteLine("=== OrderBy + ThenBy ===");
        var sortedNames = names.OrderBy(n => n.Length).ThenBy(n => n);
        foreach (var n in sortedNames) Console.WriteLine(n);

        Console.WriteLine("\n=== GroupBy (Even / Odd Numbers) ===");
        var grouped = numbers.GroupBy(n => n % 2 == 0 ? "Even" : "Odd");
        foreach (var group in grouped)
            Console.WriteLine(group.Key + ": " + string.Join(", ", group));

        Console.WriteLine("\n=== Join (Students with Marks) ===");
        var joinResult = students.Join(marks,
                                       s => s.Id,
                                       m => m.Id,
                                       (s, m) => new { s.Name, m.Score });
        foreach (var r in joinResult)
            Console.WriteLine($"{r.Name} - {r.Score}");

        Console.WriteLine("\n=== GroupJoin (Classes with Students) ===");
        var groupJoinResult = classes.GroupJoin(studentsWithClass,
                                                c => c.ClassId,
                                                s => s.ClassId,
                                                (c, stu) => new { c.ClassName, Students = stu });
        foreach (var group in groupJoinResult)
            Console.WriteLine(group.ClassName + ": " + string.Join(", ", group.Students.Select(s => s.Name)));

        Console.WriteLine("\n=== Aggregate ===");
        int sum = numbers.Aggregate((a, b) => a + b);
        int product = numbers.Aggregate((a, b) => a * b);
        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Product = " + product);
    }
}
