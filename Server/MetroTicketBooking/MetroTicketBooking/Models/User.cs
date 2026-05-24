namespace MetroTicketBooking.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = "";
        public string HashPassword { get; set; } = "";
        public string Role { get; set; } = "";

        public required ICollection<Booking> Bookings { get; set; } 
    }
}
