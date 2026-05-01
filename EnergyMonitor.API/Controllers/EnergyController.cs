using EnergyMonitor.API.Data;
using EnergyMonitor.API.Models;
using EnergyMonitor.API.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnergyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnergyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var totalItems = await _context.Sensors.CountAsync();
            
            var sensors = await _context.Sensors
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SensorDisplayViewModel 
                {
                    Id = s.Id,
                    Location = s.Location,
                    Usage = s.CurrentUsageKw,
                    Status = s.CurrentUsageKw > 100 ? "ALERTA: Alto Consumo" : "Normal"
                })
                .ToListAsync();

            return Ok(new { Total = totalItems, Page = page, Data = sensors });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSensorViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _context.Sensors.AnyAsync(s => s.DeviceCode == model.DeviceCode))
            {
                return Conflict("Dispositivo já cadastrado.");
            }

            var sensor = new EnergySensor
            {
                DeviceCode = model.DeviceCode,
                Location = model.Location,
                LastReading = DateTime.Now,
                CurrentUsageKw = 0
            };

            _context.Sensors.Add(sensor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = sensor.Id }, sensor);
        }

        [HttpPut("{id}/reading")]
        public async Task<IActionResult> UpdateReading(int id, [FromBody] double newUsage)
        {
            var sensor = await _context.Sensors.FindAsync(id);
            if (sensor == null) return NotFound();

            if (newUsage > sensor.CurrentUsageKw * 2 && sensor.CurrentUsageKw > 0)
            {

                Console.WriteLine($"[ALERTA] Salto de consumo detectado no sensor {sensor.DeviceCode}");
            }

            sensor.CurrentUsageKw = newUsage;
            sensor.LastReading = DateTime.Now;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        
        [HttpGet("compliance")]
        public async Task<IActionResult> GetComplianceReport()
        {
            var sustainableSensors = await _context.Sensors
                .Where(s => s.CurrentUsageKw < 50)
                .ToListAsync();
                
            return Ok(sustainableSensors);
        }
    }
}