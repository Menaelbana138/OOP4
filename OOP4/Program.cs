
using OOP4;

// a. Create Cinema and open it
var cinema = new Cinema();
cinema.Open();

// b. Create one of each ticket type with hardcoded data. Book all three and add to Cinema
var standardTicket = new StandardTicket("Inception", 80, "A5");
var vipTicket = new VIPTicket("Avengers", 150, true, 50);  // 150+50=200, After Tax: 228
var imaxTicket = new IMAXTicket("Dune", 130, true);

standardTicket.Book();
vipTicket.Book();
imaxTicket.Book();

cinema.AddTicket(standardTicket);
cinema.AddTicket(vipTicket);
cinema.AddTicket(imaxTicket);

// c. Print all tickets through the Cinema
cinema.Print();

// d. Clone VIP ticket, change clone's movie name, print both to prove independence
var vipClone = (VIPTicket)vipTicket.Clone();
vipClone.MovieName = "Interstellar";

Console.WriteLine("--- Clone Test ---");
Console.Write("Original : ");
vipTicket.Print();
Console.Write("Clone    : ");
vipClone.Print();
Console.WriteLine();

// e. Cancel one ticket and reprint to show updated status
standardTicket.Cancel();
Console.WriteLine("--- After Cancellation ---");
standardTicket.Print();
Console.WriteLine();

// f. Use utility method to print an array of printable tickets
var ticketsToPrint = new IPrintable[]
{
    standardTicket,
    vipTicket,
    imaxTicket
};
BookingHelper.PrintAll(ticketsToPrint);
Console.WriteLine();

// g. Close the Cinema
cinema.Close();
