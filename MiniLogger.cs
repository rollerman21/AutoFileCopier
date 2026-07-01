using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoFileCopier
{
    internal static class MiniLogger
    {
        public static void Trace(string message)
        {
            var trace = $"{DateTime.Now}: {message}";
            Console.WriteLine(trace);
            _ = File.AppendAllLinesAsync("AutoFileCopier.log", [trace]);
        }
    }
}
