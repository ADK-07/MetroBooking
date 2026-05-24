namespace MetroTicketBooking.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int RouteId { get; set; }
        public Route? Route { get; set; }
        public DateTime TravelDate { get; set; }
        public int NumberOfPassengers { get; set; }
        public decimal TotalFare { get; set; }
        public DateTime BookingTime { get; set; } = DateTime.Now;
    }
}
