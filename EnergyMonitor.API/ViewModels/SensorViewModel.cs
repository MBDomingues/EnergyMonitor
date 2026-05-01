using System.ComponentModel.DataAnnotations;

namespace EnergyMonitor.API.ViewModels
{
    public class CreateSensorViewModel
    {
        [Required(ErrorMessage = "O código do dispositivo é obrigatório")]
        public string DeviceCode { get; set; }
        
        [Required]
        public string Location { get; set; }
    }

    public class SensorDisplayViewModel
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public double Usage { get; set; }
        public string Status { get; set; }
    }
}