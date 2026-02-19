using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] arr = { "eat", "tea", "tan", "ate", "nat", "bat" };
        Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();

        foreach (string str in arr)
        {
            char[] chars = str.ToCharArray();
            Array.Sort(chars);
            string key = new string(chars);

            if (!groups.ContainsKey(key))
                groups[key] = new List<string>();

            groups[key].Add(str);
        }

        Console.WriteLine("Grouped Anagrams:");
        foreach (var group in groups.Values)
        {
            Console.WriteLine(string.Join(", ", group));
        }
    }
}
