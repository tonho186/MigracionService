using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class MigracionScheduler
    {
        private readonly IServiceProvider _provider;
        private Timer _timer;

        public MigracionScheduler(IServiceProvider provider)
        {
            _provider = provider;
        }

        public void Start()
        {
            Programar();
        }

        private void Programar()
        {
            var now = DateTime.Now;
            var next = new DateTime(now.Year, now.Month, now.Day, 23, 0, 0);

            if (now > next)
                next = next.AddDays(1);

            var delay = next - now;

            _timer = new Timer(async _ =>
            {
                await Ejecutar();
                Programar();

            }, null, delay, Timeout.InfiniteTimeSpan);
        }

        private async Task Ejecutar()
        {
            using var scope = _provider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ConfiguracionRepository>();
            var migrator = scope.ServiceProvider.GetRequiredService<ConfiguracionMigrator>();

            var registros = await repo.ObtenerActivasAsync();

            foreach (var r in registros)
                await migrator.LeerYActualizar(r.Id);
        }
    }
}
