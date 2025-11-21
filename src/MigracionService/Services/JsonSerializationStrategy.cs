using MigracionService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class JsonSerializationStrategy : ISerializationStrategy
    {
        public string Name => "JSON";

        public object Deserialize(byte[] data)
        {
            if (data == null) return null;

            string json = Encoding.UTF8.GetString(data);
            return JsonSerializer.Deserialize<object>(json);
        }

        public byte[] Serialize(object obj)
        {
            if (obj == null) return null;

            string json = JsonSerializer.Serialize(obj);
            return Encoding.UTF8.GetBytes(json);
        }
    }
}
