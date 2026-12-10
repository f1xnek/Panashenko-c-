using System;

internal class Program
{
    static void Main(string[] args)
    {
        Box<int> numberBox = new Box<int>();
        numberBox.Put(42);
        Box<string> stringBox = new Box<string>();
        stringBox.Put("Hello");
        Console.WriteLine($"Число в коробке: {numberBox.Get()}");
        Console.WriteLine($"Строка в коробке: {stringBox.Get()}");

        int x = 5;
        int y = 10;
        Utils.Swap(ref x, ref y);
        Console.WriteLine($"Числа после Swap: {x}, {y}");

        string s1 = "Hello";
        string s2 = "World";
        Utils.Swap(ref s1, ref s2);
        Console.WriteLine($"Строки после Swap: {s1}, {s2}");

        Pair<int, string> pair = new Pair<int, string>(5, "Hello");
        pair.Print();

        Console.WriteLine($"Большее число: {Utils.Max(3, 8)}");
    }
}

class Box<T>
{
    private T item;

    public void Put(T item)
    {
        this.item = item;
    }

    public T Get()
    {
        return item;
    }
}

class Utils
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0)
        {
            return a;
        }
        return b;
    }
}

class Pair<T1, T2>
{
    public T1 First;
    public T2 Second;

    public Pair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }

    public void Print()
    {
        Console.WriteLine($"Первое значение: {First}, Второе значение: {Second}");
    }
}