using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace LegacyDeserializer
{
    public class BinaryFormatterDeserializer
    {
        public static string DeserializeToJson(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            {
                var bf = new BinaryFormatter();
                var obj = bf.Deserialize(ms);

                // Serializar a JSON para enviar de regreso al proyecto .NET 8
                return Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            }
        }
    }
}
