using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);
        stack.Push(5);

        Console.Write("Enter target: ");
        int target = int.Parse(Console.ReadLine());

        int count = 0;
        bool found = false;

        foreach (int num in stack)
        {
            count++;
            if (num == target)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine($"Target was found successfully and the count = {count}");
        else
            Console.WriteLine("Target was not found");
    }
}

