using System;
using System.Collections;

static void FindSublist(ArrayList list, int target)
{
    for (int i = 0; i < list.Count; i++)
    {
        int sum = 0;
        ArrayList temp = new ArrayList();

        for (int j = i; j < list.Count; j++)
        {
            sum += (int)list[j];
            temp.Add(list[j]);

            if (sum == target)
            {
                foreach (var item in temp)
                    Console.Write(item + " ");
                return;
            }
        }
    }

    Console.WriteLine("No sublist found");
}

