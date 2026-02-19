using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Queue queue = new Queue();

        queue.Enqueue(1);
        queue.Enqueue("Apple");
        queue.Enqueue(5.28);

        foreach (var item in queue)
            Console.WriteLine(item);
    }
}

