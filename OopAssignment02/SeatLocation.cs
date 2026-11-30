using System;

public readonly struct SeatLocation
{
    public char Row { get; }
    public int Number { get; }

    public SeatLocation(char row, int number)
    {
        char normalizedRow = char.ToUpperInvariant(row);
        if (normalizedRow < 'A' || normalizedRow > 'Z' || number < 1)
            throw new ArgumentException("Seat row must be A-Z and number must be positive.");

        Row = normalizedRow;
        Number = number;
    }

    public override string ToString() => $"{Row}-{Number}";
}
