using System;
using System.Collections.Generic;

static void ReverseFirstK(Queue<int> queue, int k)
{
    Stack<int> stack = new Stack<int>();

    for (int i = 0; i < k; i++)
        stack.Push(queue.Dequeue());

    while (stack.Count > 0)
        queue.Enqueue(stack.Pop());

    int remaining = queue.Count - k;
    for (int i = 0; i < remaining; i++)
        queue.Enqueue(queue.Dequeue());
}

