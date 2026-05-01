using EnergyMonitor.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EnergySensor> Sensors { get; set; }
    }
}