using System;

class Stack<T>
{
    private T[] items = new T[10];
    private int count;

    public int Count
    {
        get { return count; }
    }

    public void Push(T item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }

        items[count] = item;
        count++;
    }

    public T Pop()
    {
        if (count == 0)
        {
            throw new Exception("Stack is empty");
        }

        count--;
        T item = items[count];
        items[count] = default(T);
        return item;
    }

    public T Peek()
    {
        if (count == 0)
        {
            throw new Exception("Stack is empty");
        }

        return items[count - 1];
    }
}

class Program
{
    static void Main()
    {
        Stack<int> stack = new Stack<int>();

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine("Count: " + stack.Count);
        Console.WriteLine("Peek: " + stack.Peek());
        Console.WriteLine("Pop: " + stack.Pop());
        Console.WriteLine("Count: " + stack.Count);
    }
}
