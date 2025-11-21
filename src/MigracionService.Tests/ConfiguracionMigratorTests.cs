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
    public class ConfiguracionMigratorTests
    {
        [Fact]
        public async void Migracion_ConvierteBinaryAJson()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("TestDb2")
                .Options;

            using var context = new AppDbContext(options);
            context.ConfiguracionesSerializadas.Add(new ConfiguracionSerializada
            {
                Id = 10,
                Nombre = "Legacy",
                TipoSerializacion = "BinaryFormatter",
                DatosSerializados = new byte[] { 0x00, 0x00, 0x01, 0x10 },
                Activo = true
            });
            await context.SaveChangesAsync();

            var repo = new ConfiguracionRepository(context);
            var proxy = new LegacyBinaryFormatterProxy("fake.exe");
            var factory = new SerializationStrategyFactory(proxy);

            var migrator = new ConfiguracionMigrator(repo, factory);

            var result = await migrator.LeerYActualizar(10);

            var updated = await context.ConfiguracionesSerializadas
                .FirstAsync(c => c.Id == 10);

            Assert.Equal("JSON", updated.TipoSerializacion);
        }
    }
}
