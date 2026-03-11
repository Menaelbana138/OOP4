namespace OOP4;

public class VIPTicket : Ticket
{
    public bool HasLoungeAccess { get; set; }
    public decimal LoungeFee { get; set; }

    public VIPTicket(string movieName, decimal basePrice, bool hasLoungeAccess, decimal loungeFee)
        : base(movieName, basePrice)
    {
        HasLoungeAccess = hasLoungeAccess;
        LoungeFee = loungeFee;
    }

    private VIPTicket(int id, string movieName, decimal basePrice, bool hasLoungeAccess, decimal loungeFee, bool isBooked)
        : base(id, movieName, basePrice, isBooked)
    {
        HasLoungeAccess = hasLoungeAccess;
        LoungeFee = loungeFee;
    }

    public override decimal CalculateTotalPrice() => (BasePrice + LoungeFee) * (1 + TaxRate);

    public override void Print()
    {
        decimal subtotal = BasePrice + LoungeFee;
        decimal total = CalculateTotalPrice();
        Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Lounge: {(HasLoungeAccess ? "Yes" : "No")} | Fee: {LoungeFee} | Price: {subtotal} | After Tax: {total:0.#} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        var clone = new VIPTicket(GetNextId(), MovieName, BasePrice, HasLoungeAccess, LoungeFee, false);
        return clone;
    }
}
