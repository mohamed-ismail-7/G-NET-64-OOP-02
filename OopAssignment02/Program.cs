using System;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--theory")
        {
            TheoryAnswers.Print();
            return;
        }

        Cinema cinema = new Cinema();
        Console.WriteLine("========== Ticket Booking ==========");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Enter data for Ticket {i + 1}:");
            string movieName = ReadMovieName("Movie Name: ");
            TicketType type = (TicketType)ReadInt(
                "Ticket Type (0=Standard, 1=VIP, 2=IMAX): ", 0, 2);
            char row = ReadRow("Seat Row (A-Z): ");
            int number = ReadInt("Seat Number: ", 1, int.MaxValue);
            double price = ReadPositiveDouble("Price: ");

            Ticket ticket = new Ticket(
                movieName, type, new SeatLocation(row, number), price);
            cinema.AddTicket(ticket);
        }

        Console.WriteLine("========== All Tickets ==========");
        for (int i = 0; i < 3; i++)
        {
            Ticket? ticket = cinema[i];
            if (ticket != null)
                Console.WriteLine($"{ticket} | After Tax: {ticket.PriceAfterTax:0.##} EGP");
        }

        Console.WriteLine("========== Search by Movie ==========");
        string searchName = ReadMovieName("Enter movie name to search: ");
        Ticket? found = cinema[searchName];
        Console.WriteLine(found == null ? "Not found" : $"Found: {found}");

        Console.WriteLine("========== Statistics ==========");
        Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");
        Console.WriteLine($"Booking Reference 1: {BookingHelper.GenerateBookingReference()}");
        Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");
        double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
        Console.WriteLine($"Group Discount (5 tickets x 80 EGP): {groupTotal:0.##} EGP (10% off applied)");
    }

    static string ReadMovieName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? name = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(name)) return name;
            Console.WriteLine("Movie name cannot be empty.");
        }
    }

    static char ReadRow(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (input?.Length == 1)
            {
                char row = char.ToUpperInvariant(input[0]);
                if (row >= 'A' && row <= 'Z') return row;
            }
            Console.WriteLine("Enter one letter from A to Z.");
        }
    }

    static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) &&
                value >= minimum && value <= maximum)
                return value;
            Console.WriteLine($"Enter an integer from {minimum} to {maximum}.");
        }
    }

    static double ReadPositiveDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double value) &&
                double.IsFinite(value) && value > 0)
                return value;
            Console.WriteLine("Enter a price greater than zero.");
        }
    }
}
