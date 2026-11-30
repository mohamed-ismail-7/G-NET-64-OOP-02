using System;

public class Ticket
{
    private static int ticketCounter = 0;
    private string movieName = "";
    private double price;

    public int TicketId { get; }

    public string MovieName
    {
        get => movieName;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                movieName = value.Trim();
        }
    }

    public TicketType Type { get; set; }
    public SeatLocation Seat { get; set; }

    public double Price
    {
        get => price;
        set
        {
            if (double.IsFinite(value) && value > 0)
                price = value;
        }
    }

    public double PriceAfterTax => Price * 1.14;

    public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
    {
        if (string.IsNullOrWhiteSpace(movieName) ||
            !double.IsFinite(price) || price <= 0)
            throw new ArgumentException("A ticket needs a movie name and a positive price.");

        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
        TicketId = ++ticketCounter;
    }

    public static int GetTotalTicketsSold() => ticketCounter;

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | {Type} | " +
               $"Seat: {Seat} | Price: {Price:0.##} EGP";
    }

    public void PrintTicket() => Console.WriteLine(this);
}
