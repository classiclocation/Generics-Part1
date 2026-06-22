using System;

class Program
{
    static T Min<T>(T first, T second, T third) where T : IComparable<T>
    {
        T min = first;

        if (second.CompareTo(min) < 0)
        {
            min = second;
        }

        if (third.CompareTo(min) < 0)
        {
            min = third;
        }

        return min;
    }

    static void Main()
    {
        Console.WriteLine("Int min: " + Min(5, 9, 3));
        Console.WriteLine("Double min: " + Min(2.5, 7.8, 4.1));
    }
}
