using System;
using System.Collections.Generic;

static int[] Intersect(int[] nums1, int[] nums2)
{
    Dictionary<int, int> dict = new Dictionary<int, int>();
    List<int> result = new List<int>();

    foreach (int num in nums1)
    {
        if (!dict.ContainsKey(num))
            dict[num] = 0;
        dict[num]++;
    }

    foreach (int num in nums2)
    {
        if (dict.ContainsKey(num) && dict[num] > 0)
        {
            result.Add(num);
            dict[num]--;
        }
    }

    return result.ToArray();
}

