using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] arr = { 1, 2, 3, 2, 4 };
        HashSet<int> set = new HashSet<int>();

        bool hasDuplicates = false;
        foreach (int num in arr)
        {
            if (!set.Add(num))
            {
                hasDuplicates = true;
                break;
            }
        }

        Console.WriteLine(hasDuplicates ? "Contains Duplicates" : "No Duplicates");
    }
}

