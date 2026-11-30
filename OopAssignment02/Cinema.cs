using System;

public class Cinema
{
    private readonly Ticket?[] tickets = new Ticket?[20];

    public Ticket? this[int index]
    {
        get => index >= 0 && index < tickets.Length ? tickets[index] : null;
        set
        {
            if (index >= 0 && index < tickets.Length)
                tickets[index] = value;
        }
    }

    public Ticket? this[string movieName]
    {
        get
        {
            foreach (Ticket? ticket in tickets)
            {
                if (ticket != null &&
                    string.Equals(ticket.MovieName, movieName, StringComparison.OrdinalIgnoreCase))
                    return ticket;
            }
            return null;
        }
    }

    public bool AddTicket(Ticket ticket)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = ticket;
                return true;
            }
        }
        return false;
    }
}
