using System;

internal class Program
{
    static void Main(string[] args)
    {
        Point p1 = new Point();
        p1.X = 1;
        p1.Y = 2;
        Point p2 = new Point();
        p2.X = 4;
        p2.Y = 6;
        Console.WriteLine($"Точка 1: ({p1.X}; {p1.Y})");
        Console.WriteLine($"Точка 2: ({p2.X}; {p2.Y})");
        double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        Console.WriteLine($"Расстояние: {distance}");

        Rectangle rect = new Rectangle();
        rect.Width = 5;
        rect.Height = 3;
        Console.WriteLine($"Площадь: {rect.Area()}, периметр: {rect.Perimeter()}");

        Book book = new Book();
        book.Title = "Отцы и дети";
        book.Author = "Тургенев";
        book.Year = 1862;
        book.Print();

        ComplexNumber a = new ComplexNumber(2, 3);
        ComplexNumber b = new ComplexNumber(1, 4);
        Console.Write("Сумма: ");
        a.Add(b).Print();
        Console.Write("Разность: ");
        a.Subtract(b).Print();
        Console.Write("Произведение: ");
        a.Multiply(b).Print();

        Color color = new Color();
        color.R = 255;
        color.G = 128;
        color.B = 0;
        Console.WriteLine($"Цвет: {color.ToHex()}");

        SimpleDate date = new SimpleDate();
        date.Day = 10;
        date.Month = 12;
        date.Year = 2024;
        if (date.IsLeapYear())
        {
            Console.WriteLine($"{date.Year} - високосный год");
        }
        else
        {
            Console.WriteLine($"{date.Year} - не високосный год");
        }
    }
}

struct Point
{
    public double X;
    public double Y;
}

struct Rectangle
{
    public double Width;
    public double Height;

    public double Area()
    {
        return Width * Height;
    }

    public double Perimeter()
    {
        return 2 * (Width + Height);
    }
}

struct Book
{
    public string Title;
    public string Author;
    public int Year;

    public void Print()
    {
        Console.WriteLine($"{Title} — {Author} ({Year})");
    }
}

struct ComplexNumber
{
    public double Real;
    public double Imag;

    public ComplexNumber(double real, double imag)
    {
        Real = real;
        Imag = imag;
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        return new ComplexNumber(Real + other.Real, Imag + other.Imag);
    }

    public ComplexNumber Subtract(ComplexNumber other)
    {
        return new ComplexNumber(Real - other.Real, Imag - other.Imag);
    }

    public ComplexNumber Multiply(ComplexNumber other)
    {
        double real = Real * other.Real - Imag * other.Imag;
        double imag = Real * other.Imag + Imag * other.Real;
        return new ComplexNumber(real, imag);
    }

    public void Print()
    {
        if (Imag >= 0)
        {
            Console.WriteLine($"{Real} + {Imag}i");
        }
        else
        {
            Console.WriteLine($"{Real} - {-Imag}i");
        }
    }
}

struct Color
{
    public int R;
    public int G;
    public int B;

    public string ToHex()
    {
        return "#" + R.ToString("X2") + G.ToString("X2") + B.ToString("X2");
    }
}

struct SimpleDate
{
    public int Day;
    public int Month;
    public int Year;

    public bool IsLeapYear()
    {
        return (Year % 4 == 0 && Year % 100 != 0) || Year % 400 == 0;
    }
}