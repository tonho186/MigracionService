using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class BinaryFormatterStrategy : ISerializationStrategy
    {
        private readonly LegacyBinaryFormatterProxy _proxy;

        public string Name => "BinaryFormatter";

        public BinaryFormatterStrategy(LegacyBinaryFormatterProxy proxy)
        {
            _proxy = proxy;
        }

        public object Deserialize(byte[] data)
        {
            var json = _proxy.Deserialize(data);
            return JsonSerializer.Deserialize<object>(json.ToString());
        }

        public byte[] Serialize(object obj)
        {
            // Siempre migramos a JSON
            string json = JsonSerializer.Serialize(obj);
            return System.Text.Encoding.UTF8.GetBytes(json);
        }
    }
}
