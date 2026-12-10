using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 1");
        Book b = new Book();
        b.Title = "Преступление и наказание";
        b.Pages = 500;
        b.PrintInfo();

        Console.WriteLine();
        Console.WriteLine("Задание 2");
        ChangeBookTitle(b);
        Console.WriteLine($"После ChangeBookTitle: {b.Title}");
        ReassignBook(b);
        Console.WriteLine($"После ReassignBook: {b.Title}");

        Console.WriteLine();
        Console.WriteLine("Задание 3");
        Rectangle r = new Rectangle();
        r.Width = 5;
        r.Height = 10;
        Console.WriteLine($"Площадь: {r.Area()}");

        Console.WriteLine();
        Console.WriteLine("Задание 4");
        Student s = new Student();
        s.Name = "Иван";
        s.Grade = 5;
        s.Grade = 10;
        s.Print();

        Console.WriteLine();
        Console.WriteLine("Задание 5");
        Phone p1 = new Phone();
        p1.Model = "Samsung";
        p1.Battery = 80;
        Phone p2 = new Phone();
        p2.Model = "Xiaomi";
        p2.Battery = 45;
        p1.ShowInfo();
        p2.ShowInfo();
    }

    static void ChangeBookTitle(Book b)
    {
        b.Title = "Идиот";
    }

    static void ReassignBook(Book b)
    {
        b = new Book();
        b.Title = "Война и мир";
    }
}

class Book
{
    public string Title = "";
    private int _pages = 1;

    public int Pages
    {
        get { return _pages; }
        set
        {
            if (value >= 1)
            {
                _pages = value;
            }
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Книга: {Title}, страниц: {Pages}");
    }
}

class Rectangle
{
    private double _width = 1;
    private double _height = 1;

    public double Width
    {
        get { return _width; }
        set
        {
            if (value > 0)
            {
                _width = value;
            }
        }
    }

    public double Height
    {
        get { return _height; }
        set
        {
            if (value > 0)
            {
                _height = value;
            }
        }
    }

    public double Area()
    {
        return Width * Height;
    }
}

class Student
{
    public string Name = "";
    private int _grade = 1;

    public int Grade
    {
        get { return _grade; }
        set
        {
            if (value >= 1 && value <= 5)
            {
                _grade = value;
            }
        }
    }

    public void Print()
    {
        Console.WriteLine($"Студент: {Name}, оценка: {Grade}");
    }
}

class Phone
{
    public string Model = "";
    private int _battery = 0;

    public int Battery
    {
        get { return _battery; }
        set
        {
            if (value >= 0 && value <= 100)
            {
                _battery = value;
            }
        }
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Телефон: {Model}, заряд: {Battery}%");
    }
}