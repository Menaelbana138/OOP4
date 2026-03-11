namespace OOP4;

/// <summary>
/// Utility class for booking operations.
/// Can print any array of printable objects without knowing their actual types.
/// </summary>
public static class BookingHelper
{
    /// <summary>
    /// Prints all printable objects in the array using interface polymorphism.
    /// </summary>
    public static void PrintAll(IPrintable[] printables)
    {
        Console.WriteLine("--- BookingHelper.PrintAll ---");
        foreach (var printable in printables)
        {
            printable.Print();
        }
    }
}
