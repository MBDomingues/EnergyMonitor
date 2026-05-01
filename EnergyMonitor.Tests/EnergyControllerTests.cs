using EnergyMonitor.API.Controllers;
using EnergyMonitor.API.Data;
using EnergyMonitor.API.Models;
using EnergyMonitor.API.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace EnergyMonitor.Tests
{
    public class EnergyControllerTests
    {
        private AppDbContext GetDatabaseContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        #region Testes GET (Listagem e Paginação)
        [Fact]
        public async Task GetAll_ReturnsPaginatedData()
        {
            var context = GetDatabaseContext();
            context.Sensors.Add(new EnergySensor { DeviceCode = "S1", Location = "L1" });
            context.Sensors.Add(new EnergySensor { DeviceCode = "S2", Location = "L2" });
            await context.SaveChangesAsync();
            
            var controller = new EnergyController(context);
            var result = await controller.GetAll(page: 1, pageSize: 1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var data = JObject.FromObject(okResult.Value!);
            Assert.Equal(1, data["Data"]?.Count());
            Assert.Equal(2, data["Total"]);
        }
        #endregion

        #region Testes POST (Criação)
        [Fact]
        public async Task Create_ValidSensor_ReturnsCreated()
        {
            var context = GetDatabaseContext();
            var controller = new EnergyController(context);
            var model = new CreateSensorViewModel { DeviceCode = "NEW-01", Location = "Auditório" };

            var result = await controller.Create(model);

            Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(1, await context.Sensors.CountAsync());
        }

        [Fact]
        public async Task Create_DuplicateDevice_ReturnsConflict()
        {
            var context = GetDatabaseContext();
            context.Sensors.Add(new EnergySensor { DeviceCode = "DUP-01", Location = "Lab" });
            await context.SaveChangesAsync();

            var controller = new EnergyController(context);
            var result = await controller.Create(new CreateSensorViewModel { DeviceCode = "DUP-01" });

            Assert.IsType<ConflictObjectResult>(result);
        }
        #endregion

        #region Testes PUT (Atualização de Leitura)
        [Fact]
        public async Task UpdateReading_ValidId_ReturnsNoContent()
        {
            var context = GetDatabaseContext();
            var sensor = new EnergySensor { DeviceCode = "S1", CurrentUsageKw = 10 };
            context.Sensors.Add(sensor);
            await context.SaveChangesAsync();

            var controller = new EnergyController(context);
            var result = await controller.UpdateReading(sensor.Id, 25.5);

            Assert.IsType<NoContentResult>(result);
            var updated = await context.Sensors.FindAsync(sensor.Id);
            Assert.Equal(25.5, updated!.CurrentUsageKw);
        }

        [Fact]
        public async Task UpdateReading_InvalidId_ReturnsNotFound()
        {
            var context = GetDatabaseContext();
            var controller = new EnergyController(context);

            var result = await controller.UpdateReading(999, 10.0);

            Assert.IsType<NotFoundResult>(result);
        }
        #endregion

        #region Testes Compliance (ESG e Contrato)
        [Fact]
        public async Task GetComplianceReport_FiltersHighUsage_AndValidatesContract()
        {
            var context = GetDatabaseContext();
            context.Sensors.Add(new EnergySensor { DeviceCode = "ECO-01", CurrentUsageKw = 10, Location = "Setor A" });
            context.Sensors.Add(new EnergySensor { DeviceCode = "WASTE-01", CurrentUsageKw = 150, Location = "Setor B" });
            await context.SaveChangesAsync();

            var controller = new EnergyController(context);
            var result = await controller.GetComplianceReport();
            
            var okResult = Assert.IsType<OkObjectResult>(result);
            
            string schemaJson = @"{
                'type': 'array',
                'items': {
                    'type': 'object',
                    'properties': {
                        'Id': { 'type': 'integer' },
                        'DeviceCode': { 'type': ['string', 'null'] },
                        'Location': { 'type': ['string', 'null'] },
                        'LastReading': { 'type': ['string', 'null'] },
                        'CurrentUsageKw': { 'type': 'number' }
                    },
                    'required': ['Id', 'DeviceCode']
                }
            }";

            JSchema schema = JSchema.Parse(schemaJson);
            JArray jsonArray = JArray.FromObject(okResult.Value!);

            bool isValid = jsonArray.IsValid(schema, out IList<string> errorMessages);
            
            if (!isValid)
            {
                foreach (var message in errorMessages) Console.WriteLine($"[FALHA NO CONTRATO] {message}");
            }

            Assert.True(isValid, "O contrato da API de compliance não condiz com o modelo de dados.");
        }
        #endregion
    }
}