using System;

public class FixedSizeList<T>
{
    private T[] items;
    private int count;

    public FixedSizeList(int capacity)
    {
        items = new T[capacity];
        count = 0;
    }

    public void Add(T item)
    {
        if (count >= items.Length)
            throw new InvalidOperationException("List is full.");

        items[count++] = item;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Invalid index.");

        return items[index];
    }
}

class Program
{
    static void Main()
    {
        FixedSizeList<string> list = new FixedSizeList<string>(2);

        list.Add("Mai");
        list.Add("Ali");

        Console.WriteLine(list.Get(0));
        Console.WriteLine(list.Get(1));
    }
}
