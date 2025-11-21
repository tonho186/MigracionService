using MigracionService.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class LegacyBinaryFormatterProxy
    {
        private readonly string _exePath;

        public LegacyBinaryFormatterProxy(string exePath)
        {
            _exePath = exePath;
        }

        public object Deserialize(byte[] data)
        {
            var temp = Path.GetTempFileName();
            File.WriteAllBytes(temp, data);

            var psi = new ProcessStartInfo
            {
                FileName = _exePath,
                ArgumentList = { temp },
                RedirectStandardOutput = true,
                UseShellExecute = false
            };

            var process = Process.Start(psi);
            var json = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            File.Delete(temp);

            return json; // JSON string → se re-deserializa más adelante
        }
    }
}
