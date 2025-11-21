using Microsoft.EntityFrameworkCore;
using MigracionService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace MigracionService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<ConfiguracionSerializada> ConfiguracionesSerializadas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConfiguracionSerializada>()
                .ToTable("ConfiguracionesSerializadas");

            modelBuilder.Entity<ConfiguracionSerializada>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<ConfiguracionSerializada>()
                .Property(c => c.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<ConfiguracionSerializada>()
                .Property(c => c.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<ConfiguracionSerializada>()
                .Property(c => c.VersionMigracion)
                .HasDefaultValue(0);
        }
    }
}
