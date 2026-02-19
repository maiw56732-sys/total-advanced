using System;

class Program
{
    static int CountGreater(int[] arr, int x)
    {
        int count = 0;
        foreach (int num in arr)
            if (num > x)
                count++;
        return count;
    }

    static void Main()
    {
        int[] arr = { 11, 5, 3 };
        int[] queries = { 1, 5, 13 };

        foreach (int q in queries)
            Console.WriteLine(CountGreater(arr, q));
    }
}

