using System;

static class TheoryAnswers
{
    public static void Print()
    {
        Console.WriteLine("Q1: BankAccount problems:");
        Console.WriteLine("- Public Balance can be changed without checking the amount.");
        Console.WriteLine("- Withdraw accepts zero, negative, or excessive amounts.");
        Console.WriteLine("Use private fields, validated properties, and a Withdraw method");
        Console.WriteLine("that accepts only an amount greater than zero and no more than the balance.");
        Console.WriteLine("Direct public fields let callers bypass rules and make future changes harder.");

        Console.WriteLine();
        Console.WriteLine("Q2: A field stores data; a property controls access to data.");
        Console.WriteLine("A property can validate input or calculate a result.");
        Console.WriteLine("Example: Ticket.PriceAfterTax is read-only and returns Price * 1.14.");

        Console.WriteLine();
        Console.WriteLine("Q3: this[int index] is an indexer. It lets a class use [] syntax.");
        Console.WriteLine("register[10] throws IndexOutOfRangeException for a five-element array.");
        Console.WriteLine("Check the bounds first; an invalid read can return null and a write can do nothing.");
        Console.WriteLine("A class can overload indexers, for example Cinema[int] and Cinema[string].");

        Console.WriteLine();
        Console.WriteLine("Q4: A static field belongs to the class and is shared by all instances.");
        Console.WriteLine("Item belongs to one Order instance. A static method cannot access Item");
        Console.WriteLine("without an Order object because it has no instance reference.");
    }
}
