using System;

class Program
{
    static T Sum<T>(T[] array)
    {
        dynamic sum = default(T);

        for (int i = 0; i < array.Length; i++)
        {
            sum += (dynamic)array[i];
        }

        return (T)sum;
    }

    static void Main()
    {
        int[] intArray = { 1, 2, 3, 4 };
        double[] doubleArray = { 1.5, 2.5, 3.5 };

        Console.WriteLine("Int sum: " + Sum(intArray));
        Console.WriteLine("Double sum: " + Sum(doubleArray));
    }
}
