namespace OOP4;

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movieName, decimal basePrice, string seatNumber)
        : base(movieName, basePrice)
    {
        SeatNumber = seatNumber;
    }

    private StandardTicket(int id, string movieName, decimal basePrice, string seatNumber, bool isBooked)
        : base(id, movieName, basePrice, isBooked)
    {
        SeatNumber = seatNumber;
    }

    public override decimal CalculateTotalPrice() => BasePrice * (1 + TaxRate);

    public override void Print()
    {
        decimal total = CalculateTotalPrice();
        Console.WriteLine($"[Ticket #{Id}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {BasePrice} | After Tax: {total:0.#} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new StandardTicket(GetNextId(), MovieName, BasePrice, SeatNumber, false);
    }
}
