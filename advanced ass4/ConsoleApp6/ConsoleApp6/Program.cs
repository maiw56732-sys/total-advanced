using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        SortedDictionary<int, string> students = new SortedDictionary<int, string>();
        students.Add(101, "Alice");
        students.Add(103, "Bob");
        students.Add(102, "Charlie");

        Console.WriteLine("Students:");
        foreach (var kvp in students)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }

        // Remove student 102
        students.Remove(102);

        Console.WriteLine("\nAfter Removing ID 102:");
        foreach (var kvp in students)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }

        // Retrieve a student
        Console.WriteLine($"\nStudent 103: {students[103]}");
    }
}

