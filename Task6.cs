using System;
using System.Collections.Generic;

class Program
{
    static List<T> FilterByTwoCriteria<T>(
        List<T> collection,
        Predicate<T> first,
        Predicate<T> second)
    {
        List<T> result = new List<T>();

        for (int i = 0; i < collection.Count; i++)
        {
            if (first(collection[i]) && second(collection[i]))
            {
                result.Add(collection[i]);
            }
        }

        return result;
    }

    static void Show<T>(List<T> collection)
    {
        for (int i = 0; i < collection.Count; i++)
        {
            Console.Write(collection[i] + " ");
        }

        Console.WriteLine();
    }

    static void Main()
    {
        List<int> numbers = new List<int> { -4, 2, 3, 6, 9, 10 };

        List<int> numberResult = FilterByTwoCriteria(
            numbers,
            number => number > 0,
            number => number % 2 == 0
        );

        List<string> words = new List<string>
        {
            "cat", "apple", "table", "car", "banana"
        };

        List<string> wordResult = FilterByTwoCriteria(
            words,
            word => word.Length > 3,
            word => word.Contains("a")
        );

        Console.Write("Numbers: ");
        Show(numberResult);

        Console.Write("Words: ");
        Show(wordResult);
    }
}
