using System;
using System.Collections;

class Program
{
    static void Main()
    {
        int[] arr = { 1, 2, 2, 3, 1, 4, 2 };
        Hashtable freq = new Hashtable();

        foreach (int num in arr)
        {
            if (freq.ContainsKey(num))
                freq[num] = (int)freq[num] + 1;
            else
                freq[num] = 1;
        }

        Console.WriteLine("Frequencies:");
        foreach (DictionaryEntry entry in freq)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }
}

