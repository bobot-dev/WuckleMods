using BepInEx.Configuration;
using HarmonyLib;
using TMPro;

namespace BobotQOL.AmmoPouches;

public class AmmoSpiraclesPouches
{
    public static ConfigEntry<bool> enabled;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Inventory", "Ammo Spiracles Pouches", false, "!! Disables leaderboard submissions !!\n");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(AmmoSpiraclesPouches));
    }
    
}
