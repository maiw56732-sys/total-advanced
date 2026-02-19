using System;
using System.Collections.Generic;

class Program
{
    static bool IsBalanced(string str)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char ch in str)
        {
            if (ch == '(' || ch == '[' || ch == '{')
                stack.Push(ch);
            else if (ch == ')' || ch == ']' || ch == '}')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                if ((ch == ')' && top != '(') ||
                    (ch == ']' && top != '[') ||
                    (ch == '}' && top != '{'))
                    return false;
            }
        }

        return stack.Count == 0;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter parentheses string: ");
        string input = Console.ReadLine();

        if (IsBalanced(input))
            Console.WriteLine("Balanced");
        else
            Console.WriteLine("Not Balanced");
    }
}
