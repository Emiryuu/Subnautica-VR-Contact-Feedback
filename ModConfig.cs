using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace VR_Avatar_Contact_Feedback_Mod
{
    [Menu("VR Avatar Contact Feedback")]
    public class ModConfig : ConfigFile
    {
        [Toggle("Enable environmental contact haptics")]
        public bool HapticsEnabled = true;
    }
}