namespace G_NET_12_OOP03.TicketBookingSystem
{
    internal class Ticket
    {
        private static int _totalTickets = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }
        public decimal Price { get; protected set; }
        public decimal PriceAfterTax => Price * 1.14m;

        public Ticket(string movieName, decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be greater than 0.");

            _totalTickets++;
            TicketId = _totalTickets;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTickets() => _totalTickets;

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP";
        }
    }
}
