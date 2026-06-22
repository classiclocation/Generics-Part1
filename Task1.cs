using System;

class Program
{
    static T Max<T>(T first, T second, T third) where T : IComparable<T>
    {
        T max = first;

        if (second.CompareTo(max) > 0)
        {
            max = second;
        }

        if (third.CompareTo(max) > 0)
        {
            max = third;
        }

        return max;
    }

    static void Main()
    {
        Console.WriteLine("Int max: " + Max(5, 9, 3));
        Console.WriteLine("Double max: " + Max(2.5, 7.8, 4.1));
    }
}
