namespace G_NET_12_OOP03.TicketBookingSystem
{
    internal class StandardTicket : Ticket
    {
        public SeatLocation Seat { get; set; }

        public StandardTicket(string movieName, decimal price, SeatLocation seat) : base(movieName, price)
        {
            Seat = seat;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Seat: {Seat}";
        }
    }
}
