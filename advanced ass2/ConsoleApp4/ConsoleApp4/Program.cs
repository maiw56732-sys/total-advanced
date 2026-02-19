using System;

class Program
{
    static bool IsPalindrome(int[] arr)
    {
        int left = 0, right = arr.Length - 1;

        while (left < right)
        {
            if (arr[left] != arr[right])
                return false;
            left++;
            right--;
        }
        return true;
    }

    static void Main()
    {
        int[] arr = { 1, 3, 2, 3, 1 };

        Console.WriteLine(IsPalindrome(arr) ? "YES" : "NO");
    }
}

