using System;

namespace MovieTicketBookingSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public Customer Customer { get; set; }
        public Movie Movie { get; set; }
        public Show Show { get; set; }
        public int TicketCount { get; set; }
        public decimal Amount { get; set; }
        public DateTime BookingDate { get; set; }
    }
}