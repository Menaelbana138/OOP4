namespace OOP4;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movieName, decimal basePrice, bool is3D)
        : base(movieName, basePrice)
    {
        Is3D = is3D;
    }

    private IMAXTicket(int id, string movieName, decimal basePrice, bool is3D, bool isBooked)
        : base(id, movieName, basePrice, isBooked)
    {
        Is3D = is3D;
    }

    public override decimal CalculateTotalPrice() => BasePrice * (1 + TaxRate);

    public override void Print()
    {
        decimal total = CalculateTotalPrice();
        Console.WriteLine($"[Ticket #{Id}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {BasePrice} | After Tax: {total:0.#} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new IMAXTicket(GetNextId(), MovieName, BasePrice, Is3D, false);
    }
}
