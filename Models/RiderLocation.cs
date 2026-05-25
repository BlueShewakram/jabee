namespace JollibeeApp.Models
{
    public class RiderLocation
    {
        public string RiderId { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string LastUpdated { get; set; } = string.Empty;
    }
}
