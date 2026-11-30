public static class BookingHelper
{
    private static int bookingCounter = 0;

    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
    {
        double total = numberOfTickets * pricePerTicket;
        return numberOfTickets >= 5 ? total * 0.9 : total;
    }

    public static string GenerateBookingReference()
    {
        bookingCounter++;
        return $"BK-{bookingCounter}";
    }
}
