using System;

public class Range<T> where T : IComparable<T>
{
    private T min;
    private T max;

    public Range(T minimum, T maximum)
    {
        if (minimum.CompareTo(maximum) > 0)
            throw new ArgumentException("Minimum cannot be greater than Maximum");

        min = minimum;
        max = maximum;
    }

    public bool IsInRange(T value)
    {
        return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
    }

    public dynamic Length()
    {
        return (dynamic)max - (dynamic)min;
    }
}

class Program
{
    static void Main()
    {
        Range<int> range = new Range<int>(10, 20);

        Console.WriteLine(range.IsInRange(15));
        Console.WriteLine(range.IsInRange(25));
        Console.WriteLine("Length: " + range.Length());
    }
}
