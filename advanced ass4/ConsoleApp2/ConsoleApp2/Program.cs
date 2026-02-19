using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Hashtable table = new Hashtable();
        table["a"] = 10;
        table["b"] = 25;
        table["c"] = 15;

        string maxKey = null;
        int maxValue = int.MinValue;

        foreach (DictionaryEntry entry in table)
        {
            if ((int)entry.Value > maxValue)
            {
                maxValue = (int)entry.Value;
                maxKey = (string)entry.Key;
            }
        }

        Console.WriteLine($"Key with highest value: {maxKey} ({maxValue})");
    }
}

