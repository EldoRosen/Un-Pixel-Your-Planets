using System;
using System.IO;
using VRage.FileSystem;
using VRage.Utils;

namespace UnPixelYourPlanets
{
    internal static class Config
    {
        public static bool Enabled = true;
        public static int CellSize = 256;          // metres: 512, 256 or 128

        private static string FilePath => Path.Combine(MyFileSystem.UserDataPath, "Storage", "UnPixelYourPlanets.cfg");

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
                        CellSize = parts[1].Trim() == "512" ? 512 : parts[1].Trim() == "128" ? 128 : 256;
                }
            }
            catch (Exception e)
            {
                MyLog.Default.WriteLine("UnPixelYourPlanets: settings not read. " + e.Message);
            }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllLines(FilePath, new[] { "Enabled=" + (Enabled ? "true" : "false"), "CellSize=" + CellSize });
            }
            catch (Exception e)
            {
                MyLog.Default.WriteLine("UnPixelYourPlanets: settings not saved. " + e.Message);
            }
        }
    }
}
