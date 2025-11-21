using Microsoft.EntityFrameworkCore;
using MigracionService.Data;
using MigracionService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class ConfiguracionRepository
    {
        private readonly AppDbContext _context;

        public ConfiguracionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ConfiguracionSerializada>> ObtenerActivasAsync()
        {
            return await _context.ConfiguracionesSerializadas
                .Where(c => c.Activo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ConfiguracionSerializada> ObtenerPorIdAsync(int id)
        {
            return await _context.ConfiguracionesSerializadas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.Activo);
        }

        public async Task ActualizarAsync(ConfiguracionSerializada config)
        {
            _context.ConfiguracionesSerializadas.Update(config);
            await _context.SaveChangesAsync();
        }
    }
}
