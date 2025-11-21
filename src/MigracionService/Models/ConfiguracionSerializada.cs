using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigracionService.Models
{
    public class ConfiguracionSerializada
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public byte[] DatosSerializados { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Activo { get; set; }
        public string TipoSerializacion { get; set; }
        public int VersionMigracion { get; set; }
    }
}
