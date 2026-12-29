using System;
using System.IO;
using VRage.FileSystem;
using VRage.Utils;

namespace FarPlanetDetail
{
    internal static class Config
    {
        public static bool Enabled = true;
        public static bool Fine;                   // 128 m instead of 256 m

        private static string FilePath => Path.Combine(MyFileSystem.UserDataPath, "Storage", "FarPlanetDetail.cfg");

        public static void Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return;
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    var parts = line.Split('=');
                    if (parts.Length != 2)
                        continue;
                    if (parts[0].Trim() == "Enabled")
                        Enabled = parts[1].Trim() != "false";
                    if (parts[0].Trim() == "CellSize")
                        Fine = parts[1].Trim() == "128";
                }
            }
            catch (Exception e)
            {
                MyLog.Default.WriteLine("FarPlanetDetail: settings not read. " + e.Message);
            }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllLines(FilePath, new[] { "Enabled=" + (Enabled ? "true" : "false"), "CellSize=" + (Fine ? "128" : "256") });
            }
            catch (Exception e)
            {
                MyLog.Default.WriteLine("FarPlanetDetail: settings not saved. " + e.Message);
            }
        }
    }
}
