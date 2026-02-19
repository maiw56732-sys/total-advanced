using System;
using System.Collections.Generic;

class Program
{
    static void ReverseQueue(Queue<int> queue)
    {
        Stack<int> stack = new Stack<int>();

        while (queue.Count > 0)
            stack.Push(queue.Dequeue());

        while (stack.Count > 0)
            queue.Enqueue(stack.Pop());
    }

    static void Main()
    {
        Queue<int> queue = new Queue<int>();

        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Enqueue(4);
        queue.Enqueue(5);

        Console.WriteLine("Original Queue:");
        foreach (int item in queue)
            Console.Write(item + " ");

        ReverseQueue(queue);

        Console.WriteLine("\nReversed Queue:");
        foreach (int item in queue)
            Console.Write(item + " ");
    }
}
