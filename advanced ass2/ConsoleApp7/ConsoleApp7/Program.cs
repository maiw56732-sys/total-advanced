using System;
using System.Collections.Generic;

static int[] RemoveDuplicates(int[] arr)
{
    HashSet<int> set = new HashSet<int>(arr);
    return new List<int>(set).ToArray();
}

