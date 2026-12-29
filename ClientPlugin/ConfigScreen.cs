using System.Text;
using Sandbox.Graphics.GUI;
using VRageMath;

namespace UnPixelYourPlanets
{
    internal class ConfigScreen : MyGuiScreenBase
    {
        public ConfigScreen() : base(new Vector2(0.5f, 0.5f), new Vector4(1f, 1f, 1f, 0.95f), new Vector2(0.5f, 0.36f))
        {
            EnabledBackgroundFade = true;
            CloseButtonEnabled = true;
            RecreateControls(true);
        }

        public override string GetFriendlyName()
        {
            return "UnPixelYourPlanetsConfig";
        }

        public override void RecreateControls(bool constructor)
        {
            base.RecreateControls(constructor);
            AddCaption("Un-Pixel Your Planets");
            Controls.Add(new MyGuiControlLabel(new Vector2(-0.2f, -0.06f), text: "Sharper planets from far away"));
            var enabled = new MyGuiControlCheckbox(new Vector2(0.19f, -0.06f), isChecked: Config.Enabled);
            Controls.Add(enabled);
            Controls.Add(new MyGuiControlLabel(new Vector2(-0.2f, 0f), text: "Detail"));
            var size = new MyGuiControlCombobox(new Vector2(0.1f, 0f), new Vector2(0.22f, 0.04f));
            size.AddItem(512, "512 m (light)", 0);
            size.AddItem(256, "256 m (recommended)", 1);
            size.AddItem(128, "128 m (heavy)", 2);
            size.SelectItemByKey(Config.CellSize, false);
            size.SetToolTip("With the game's Voxel quality on Low, 512 m is always used.");
            Controls.Add(size);
            Controls.Add(new MyGuiControlButton(new Vector2(0f, 0.11f), text: new StringBuilder("OK"), onButtonClick: _ =>
            {
                int cells = (int)size.GetSelectedKey();
                if (enabled.IsChecked != Config.Enabled || cells != Config.CellSize)
                {
                    Config.Enabled = enabled.IsChecked;
                    Config.CellSize = cells;
                    Plugin.ConfigChanged();
                }
                CloseScreen();
            }));
        }
    }
}
