using System;
using System.Collections.Generic;

internal class Program
{
    static void Main(string[] args)
    {
        List<Movie> movies = new List<Movie>();
        movies.Add(new Movie("Интерстеллар", 169));
        movies.Add(new Movie("Начало", 148));
        movies.Add(new Movie("Матрица", 136));

        CinemaHall hall = new CinemaHall(10);
        BookingService service = new BookingService(movies, hall);

        Console.Write("Введите ваше имя: ");
        Customer customer = new Customer(Console.ReadLine() ?? "");

        bool work = true;
        while (work)
        {
            Console.WriteLine();
            Console.WriteLine("1 - забронировать, 2 - отменить, 0 - выход");
            string choice = Console.ReadLine() ?? "0";

            if (choice == "1")
            {
                service.MakeBooking(customer);
            }
            else if (choice == "2")
            {
                service.CancelBooking(customer);
            }
            else if (choice == "0")
            {
                work = false;
            }
        }

        customer.ShowBookings();
        hall.ShowBookedSeats();
        hall.ShowScheme();
    }
}

class Movie
{
    public string Title;
    public int Duration;

    public Movie(string title, int duration)
    {
        Title = title;
        Duration = duration;
    }
}

class Seat
{
    public int Number;
    public bool IsBooked;

    public Seat(int number)
    {
        Number = number;
        IsBooked = false;
    }

    public bool Reserve()
    {
        if (IsBooked)
        {
            return false;
        }
        IsBooked = true;
        return true;
    }

    public void Cancel()
    {
        IsBooked = false;
    }
}

class CinemaHall
{
    public List<Seat> Seats = new List<Seat>();

    public CinemaHall(int count)
    {
        for (int i = 1; i <= count; i++)
        {
            Seats.Add(new Seat(i));
        }
    }

    public void ShowFreeSeats()
    {
        Console.Write("Свободные места: ");
        foreach (Seat seat in Seats)
        {
            if (!seat.IsBooked)
            {
                Console.Write(seat.Number + " ");
            }
        }
        Console.WriteLine();
    }

    public void ShowBookedSeats()
    {
        Console.Write("Занятые места: ");
        foreach (Seat seat in Seats)
        {
            if (seat.IsBooked)
            {
                Console.Write(seat.Number + " ");
            }
        }
        Console.WriteLine();
    }

    public void ShowScheme()
    {
        Console.WriteLine("Схема зала (X - занято):");
        foreach (Seat seat in Seats)
        {
            if (seat.IsBooked)
            {
                Console.Write("[X] ");
            }
            else
            {
                Console.Write($"[{seat.Number}] ");
            }
        }
        Console.WriteLine();
    }
}

class Booking
{
    public Movie Movie;
    public Seat Seat;

    public Booking(Movie movie, Seat seat)
    {
        Movie = movie;
        Seat = seat;
    }
}

class Customer
{
    public string Name;
    public List<Booking> Bookings = new List<Booking>();

    public Customer(string name)
    {
        Name = name;
    }

    public void ShowBookings()
    {
        Console.WriteLine($"Бронирования клиента {Name}:");
        for (int i = 0; i < Bookings.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Bookings[i].Movie.Title}, место {Bookings[i].Seat.Number}");
        }
    }
}

class BookingService
{
    private List<Movie> movies;
    private CinemaHall hall;

    public BookingService(List<Movie> movieList, CinemaHall cinemaHall)
    {
        movies = movieList;
        hall = cinemaHall;
    }

    private int ReadNumber(string text, int max)
    {
        Console.Write(text);
        int number;
        if (int.TryParse(Console.ReadLine(), out number) && number >= 1 && number <= max)
        {
            return number;
        }
        Console.WriteLine("Неверный ввод");
        return 0;
    }

    public void MakeBooking(Customer customer)
    {
        for (int i = 0; i < movies.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {movies[i].Title} ({movies[i].Duration} мин)");
        }

        int movieNumber = ReadNumber("Выберите фильм: ", movies.Count);
        if (movieNumber == 0)
        {
            return;
        }

        hall.ShowFreeSeats();
        int seatNumber = ReadNumber("Выберите место: ", hall.Seats.Count);
        if (seatNumber == 0)
        {
            return;
        }

        Seat seat = hall.Seats[seatNumber - 1];
        if (seat.Reserve())
        {
            customer.Bookings.Add(new Booking(movies[movieNumber - 1], seat));
            Console.WriteLine("Место забронировано");
        }
        else
        {
            Console.WriteLine("Это место уже занято");
        }
    }

    public void CancelBooking(Customer customer)
    {
        if (customer.Bookings.Count == 0)
        {
            Console.WriteLine("Бронирований нет");
            return;
        }

        customer.ShowBookings();
        int number = ReadNumber("Какое отменить: ", customer.Bookings.Count);
        if (number == 0)
        {
            return;
        }

        customer.Bookings[number - 1].Seat.Cancel();
        customer.Bookings.RemoveAt(number - 1);
        Console.WriteLine("Бронирование отменено");
    }
}