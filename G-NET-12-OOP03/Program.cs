#region OOP3 PART1
// Q1
// A - Composition (strong ownership, child cannot exist without parent)
// B - Association 
// C - Inheritance (is-a relationship, child can exist without parent)
// D - Aggregation (weak ownership, child can exist without parent)
// E - Dependency 

// Q2 
// A - A child class can access protected parent members in any assembly , but through object is not possible
// B -
// protected internal is accessible from the same assembly OR any subclass (in any assembly).
// private protected is accessible only from a subclass that is in the same assembly.

// C- 
// Sealed on class: the class cannot be inherited from
// Sealed on method: the method cannot be overridden in derived classes

// D- Yes, we can create an object from a sealed class using new. sealed only prevents inheritance.


#endregion

#region OOP03 Part 2
using G_NET_12_OOP03.TicketBookingSystem;

Cinema cinema = new Cinema("Grand Cinema");
cinema.OpenCinema();
Console.WriteLine();

StandardTicket t1 = new StandardTicket("Inception", 120, new SeatLocation('A', 5));
VIPTicket t2 = new VIPTicket("Avengers", 200, true);
IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

cinema.AddTicket(t1);
cinema.AddTicket(t2);
cinema.AddTicket(t3);

cinema.PrintAllTickets();
Console.WriteLine();

Console.WriteLine("========== Statistics ==========");
Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
Console.WriteLine();

for (int i = 1; i <= Ticket.GetTotalTickets(); i++)
{
    Console.WriteLine($"Booking Ref {i}: {BookingHelper.GenerateBookingReference()}");
}

Console.WriteLine();
cinema.CloseCinema();
#endregion
