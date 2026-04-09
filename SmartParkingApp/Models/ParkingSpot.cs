namespace SmartParkingApp.Models
{
    public class ParkingSpot
    {
        public int Id { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Address { get; set; } = "";
        public bool IsAvailable { get; set; }
        public DateTime TimeReported { get; set; }
    }
}