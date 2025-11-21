using Microsoft.EntityFrameworkCore;
using MigracionService.Data;
using MigracionService.Models;
using MigracionService.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MigracionService.Tests
{
    public class ConfiguracionRepositoryTests
    {
        [Fact]
        public async Task ObtenerPorIdAsync_RetornaElemento()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("TestDb1")
                .Options;

            using var context = new AppDbContext(options);
            context.ConfiguracionesSerializadas.Add(new ConfiguracionSerializada
            {
                Id = 1,
                Nombre = "Test",
                Activo = true
            });
            await context.SaveChangesAsync();

            var repo = new ConfiguracionRepository(context);

            var result = await repo.ObtenerPorIdAsync(1);

            Assert.NotNull(result);
        }
    }
}
