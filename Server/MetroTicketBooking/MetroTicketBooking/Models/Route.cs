namespace MetroTicketBooking.Models
{
    public class Route
    {
        public int Id { get; set; }
        public int SourceStationId { get; set; }
        public int DestinationStationId { get; set; }
        public decimal Distance { get; set; }
        public decimal Fare { get; set; }
        public Station? SourceStation { get; set; }
        public Station? DestinationStation { get; set; }
    }
}
