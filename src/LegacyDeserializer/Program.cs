using LegacyDeserializer.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace LegacyDeserializer
{
    internal class Program
    {
        static int Main(string[] args)
        {
            try
            {
                if (args.Length == 0)
                {
                    Console.Error.WriteLine("ERROR: Se debe proporcionar la ruta del archivo binario.");
                    return 1;
                }

                string path = args[0];

                if (!File.Exists(path))
                {
                    Console.Error.WriteLine("ERROR: El archivo no existe: " + path);
                    return 2;
                }

                // Leer bytes
                byte[] bytes = File.ReadAllBytes(path);

                ConfiguracionCompleja obj;

                using (var ms = new MemoryStream(bytes))
                {
#pragma warning disable SYSLIB0011
                    BinaryFormatter bf = new BinaryFormatter();
                    obj = (ConfiguracionCompleja)bf.Deserialize(ms);
#pragma warning restore SYSLIB0011
                }

                // Serializar a JSON seguro
                string json = JsonConvert.SerializeObject(obj);

                Console.WriteLine(json);
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ERROR: " + ex.Message);
                return 99;
            }
        }
    }
}
