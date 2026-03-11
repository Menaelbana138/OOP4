namespace OOP4;

public class Cinema : IPrintable
{
    private readonly List<Ticket> _tickets = new();

    public void Open()
    {
        Console.WriteLine("=== Cinema Opened ===");
        Console.WriteLine();
    }

    public void Close()
    {
        Console.WriteLine("=== Cinema Closed ===");
    }

    public void AddTicket(Ticket ticket)
    {
        _tickets.Add(ticket);
    }

    /// <summary>
    /// Prints all tickets using the IPrintable contract.
    /// </summary>
    public void Print()
    {
        Console.WriteLine("--- All Tickets ---");
        foreach (var ticket in _tickets)
        {
            ticket.Print();
        }
        Console.WriteLine();
    }

    public IReadOnlyList<Ticket> GetTickets() => _tickets;
}
