using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MigracionService.Data;
using MigracionService.Models;
using MigracionService.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MigracionService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("Default")));

            services.AddScoped<ConfiguracionRepository>();
            services.AddSingleton(new LegacyBinaryFormatterProxy(
                Path.Combine(AppContext.BaseDirectory, config["LegacyDeserializer:Path"])
            ));

            services.AddSingleton<SerializationStrategyFactory>();
            services.AddScoped<ConfiguracionMigrator>();
            services.AddSingleton<MigracionScheduler>();

            var provider = services.BuildServiceProvider();

            provider.GetRequiredService<MigracionScheduler>().Start();

            Console.WriteLine("Servicio en ejecución.");
        }
    }
}