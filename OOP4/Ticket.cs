namespace OOP4;

/// <summary>
/// Base ticket class - all ticket types inherit from this.
/// </summary>
public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    private static int _nextId = 1;

    public int Id { get; protected set; }
    public string MovieName { get; set; } = string.Empty;
    public decimal BasePrice { get; protected set; }
    public bool IsBooked { get; protected set; }

    protected const decimal TaxRate = 0.14m;

    protected Ticket(string movieName, decimal basePrice)
    {
        Id = _nextId++;
        MovieName = movieName;
        BasePrice = basePrice;
    }

    protected Ticket(int id, string movieName, decimal basePrice, bool isBooked)
    {
        Id = id;
        MovieName = movieName;
        BasePrice = basePrice;
        IsBooked = isBooked;
    }

    public abstract decimal CalculateTotalPrice();

    public abstract void Print();

    public bool Book()
    {
        if (IsBooked)
            return false;

        IsBooked = true;
        return true;
    }

    public bool Cancel()
    {
        if (!IsBooked)
            return false;

        IsBooked = false;
        return true;
    }

    public abstract object Clone();

    /// <summary>
    /// Returns next available ticket ID and increments the counter.
    /// </summary>
    protected static int GetNextId() => _nextId++;
}
