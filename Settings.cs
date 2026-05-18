using System;
using System.IO;
using System.Reflection;

namespace BCS_Loader
{
    static class Settings
    {
        static readonly string FilePath = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
            "bcs_settings.ini");

        public static string RemoteIp    = "127.0.0.1";
        public static int    RemotePort  = 3000;
        public static int    RemoteDelay = 1000;

        public static void Load()
        {
            if (!File.Exists(FilePath)) return;
            foreach (var line in File.ReadAllLines(FilePath))
            {
                var idx = line.IndexOf('=');
                if (idx < 0) continue;
                var key = line.Substring(0, idx).Trim();
                var val = line.Substring(idx + 1).Trim();
                switch (key)
                {
                    case "RemoteIp":    RemoteIp = val; break;
                    case "RemotePort":  int.TryParse(val, out RemotePort);  break;
                    case "RemoteDelay": int.TryParse(val, out RemoteDelay); break;
                }
            }
        }

        public static void Save()
        {
            File.WriteAllLines(FilePath, new[]
            {
                "RemoteIp="    + RemoteIp,
                "RemotePort="  + RemotePort,
                "RemoteDelay=" + RemoteDelay
            });
        }
    }
}
