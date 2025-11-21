using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LegacyDeserializer.Models
{
    [Serializable]
    public class ConfiguracionCompleja
    {
        public int Id { get; set; }
        public string Parametro { get; set; }
        public Dictionary<string, object> Opciones { get; set; }
        public DateTime UltimaActualizacion { get; set; }
        public List<string> Dependencias { get; set; }
    }
}
