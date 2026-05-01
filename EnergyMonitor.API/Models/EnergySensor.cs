namespace EnergyMonitor.API.Models
{
    public class EnergySensor
    {
        public int Id { get; set; }
        public string DeviceCode { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public double CurrentUsageKw { get; set; }
        public DateTime LastReading { get; set; }
    }
}