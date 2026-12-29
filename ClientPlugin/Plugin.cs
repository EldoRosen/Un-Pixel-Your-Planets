using System;
using System.Reflection;
using Sandbox.Game.EntityComponents.Renders;
using Sandbox.Graphics.GUI;
using VRage.Plugins;
using VRage.Utils;
using VRage.Voxels.Clipmap;

[assembly: AssemblyVersion("1.0.1.0")]

namespace UnPixelYourPlanets
{
    /// <summary>
    /// Keeps distant planet ground from getting too coarse. The game doubles the size of the ground cells with
    /// distance (1 km from about 50 km away on High), which makes planets look like pixels from space.
    /// Near ground stays exactly as the player's Voxel quality sets it.
    /// </summary>
    public class Plugin : IPlugin
    {
        private const string Group = "Planet";
        private const int FarRange = 400000;      // metres: 256 m cells up to here, then doubling as usual

        private static int[] seen;                // the ranges checked last, so nothing is done until they change
        private static MyVoxelClipmapSettings original;
        private static bool failed;

        public void Init(object gameInstance)
        {
            Config.Load();
        }

        public void Update()
        {
            if (failed)
                return;
            try
            {
                Apply();
            }
            catch (Exception e)
            {
                failed = true;                     // never spam or break the game after a game update
                MyLog.Default.WriteLine("UnPixelYourPlanets: switched off. " + e);
            }
        }

        public void Dispose()
        {
        }

        /// <summary>Called by Pulsar's plugin settings button.</summary>
        public void OpenConfigDialog()
        {
            MyGuiSandbox.AddScreen(new ConfigScreen());
        }

        private static void Apply()
        {
            var current = MyVoxelClipmapSettings.GetSettings(Group);
            if (current.LodRanges == seen)
                return;
            seen = current.LodRanges;
            // The game (re)sets its own preset at start and whenever the graphics options change.
            if (Array.FindIndex(MyVoxelClipmapSettingsPresets.PlanetSettings, p => p.LodRanges == current.LodRanges) < 0)
                return;
            original = current;
            if (Config.Enabled)
                Set();
        }

        private static void Set()
        {
            var settings = original;
            int cellSize = Config.CellSize;
            // On Low the game splits the ground into 16-cell blocks, so fine cells mean far too many blocks.
            if (original.CellSizeLg2 < 5 && cellSize < 512)
                cellSize = 512;
            settings.LodRanges = Refine(original.LodRanges, Level(cellSize));
            seen = settings.LodRanges;
            MyVoxelClipmapSettings.SetSettingsForGroup(Group, settings);
            MyRenderComponentVoxelMap.RefreshClipmapSettings();
            MyLog.Default.WriteLine("UnPixelYourPlanets: distant ground cells " + cellSize + " m");
        }

        /// <summary>Extends the range of the given detail level and all coarser ones; never makes anything coarser.</summary>
        internal static int[] Refine(int[] ranges, int level)
        {
            var result = (int[])ranges.Clone();
            for (int i = level; i < result.Length; i++)
            {
                double wanted = FarRange * Math.Pow(2, i - 8);
                result[i] = (int)Math.Min(int.MaxValue, Math.Max(result[i], wanted));
            }
            return result;
        }

        private static int Level(int cellSize)
        {
            return cellSize == 512 ? 9 : cellSize == 128 ? 7 : 8;
        }

        internal static void ConfigChanged()
        {
            Config.Save();
            if (failed || original.LodRanges == null)
                return;
            if (Config.Enabled)
            {
                Set();
                return;
            }
            MyVoxelClipmapSettings.SetSettingsForGroup(Group, original);
            seen = original.LodRanges;
            MyRenderComponentVoxelMap.RefreshClipmapSettings();
        }
    }
}
