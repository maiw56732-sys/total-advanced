using System;
using System.Collections.Generic;

class Program
{
    static List<int> GetEvenNumbers(List<int> numbers)
    {
        List<int> result = new List<int>();

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
                result.Add(num);
        }

        return result;
    }

    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

        List<int> evens = GetEvenNumbers(numbers);

        foreach (int num in evens)
            Console.Write(num + " ");
    }
}
