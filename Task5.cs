using System;

class Queue<T>
{
    private T[] items = new T[10];
    private int count;

    public int Count
    {
        get { return count; }
    }

    public void Enqueue(T item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }

        items[count] = item;
        count++;
    }

    public T Dequeue()
    {
        if (count == 0)
        {
            throw new Exception("Queue is empty");
        }

        T item = items[0];

        for (int i = 0; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        count--;
        items[count] = default(T);
        return item;
    }

    public T Peek()
    {
        if (count == 0)
        {
            throw new Exception("Queue is empty");
        }

        return items[0];
    }
}

class Program
{
    static void Main()
    {
        Queue<string> queue = new Queue<string>();

        queue.Enqueue("One");
        queue.Enqueue("Two");
        queue.Enqueue("Three");

        Console.WriteLine("Count: " + queue.Count);
        Console.WriteLine("Peek: " + queue.Peek());
        Console.WriteLine("Dequeue: " + queue.Dequeue());
        Console.WriteLine("Count: " + queue.Count);
    }
}
