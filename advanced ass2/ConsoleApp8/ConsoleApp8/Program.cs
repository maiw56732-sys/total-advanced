using System.Collections;

static void RemoveOdds(ArrayList list)
{
    for (int i = list.Count - 1; i >= 0; i--)
    {
        if ((int)list[i] % 2 != 0)
            list.RemoveAt(i);
    }
}
