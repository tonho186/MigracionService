using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class SerializationStrategyFactory
    {
        private readonly ISerializationStrategy _json;
        private readonly ISerializationStrategy _binary;

        public SerializationStrategyFactory(LegacyBinaryFormatterProxy proxy)
        {
            _json = new JsonSerializationStrategy();
            _binary = new BinaryFormatterStrategy(proxy);
        }

        public ISerializationStrategy DetectStrategy(byte[] data, string tipo)
        {
            if (tipo == "JSON") return _json;
            if (tipo == "BinaryFormatter") return _binary;

            if (data == null || data.Length < 5) return _json;

            if (data[0] == 0x00 && data[1] == 0x00 && data[2] == 0x01)
                return _binary;

            return _json;
        }
    }
}
