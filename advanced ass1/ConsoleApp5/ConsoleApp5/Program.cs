using System;
using System.Collections.Generic;

class Program
{
    static int FirstNonRepeated(string str)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>();

        foreach (char c in str)
        {
            if (counts.ContainsKey(c))
                counts[c]++;
            else
                counts[c] = 1;
        }

        for (int i = 0; i < str.Length; i++)
        {
            if (counts[str[i]] == 1)
                return i;
        }

        return -1;
    }

    static void Main()
    {
        string input = "swiss";

        int index = FirstNonRepeated(input);

        Console.WriteLine("First non-repeated character index: " + index);
    }
}

