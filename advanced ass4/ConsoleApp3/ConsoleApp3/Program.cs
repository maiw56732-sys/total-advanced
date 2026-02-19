using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Hashtable table = new Hashtable();
        table["key1"] = "apple";
        table["key2"] = "banana";
        table["key3"] = "apple";

        Console.Write("Enter target value: ");
        string targetValue = Console.ReadLine();

        bool found = false;
        foreach (DictionaryEntry entry in table)
        {
            if ((string)entry.Value == targetValue)
            {
                Console.WriteLine(entry.Key);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Key not found");
    }
}

