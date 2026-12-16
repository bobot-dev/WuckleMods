using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using BobotQOL.BlinkEye;
using BobotQOL.FOV;
using BobotQOL.HoldInput;
using BobotQOL.InventoryCapacity;
using BobotQOL.Photosensitivity;
using UnityEngine;

namespace BobotQOL;

[HarmonyPatch]
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public static new ManualLogSource Logger;

    public static AssetBundle assetBundle;
    public static Harmony harmony;
    

    void Awake()
    {
        Logger = base.Logger;
        
        assetBundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Info.Location), "bobotqol"));
        
        harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        BlinkEyeQOL.Init(Config);
        FlashlightHoldInput.Init(Config);
        PumpHoldInput.Init(Config);
        InventoryCapacityDisplay.Init(Config);
        FOVLimiter.Init(Config);
        GrenadeFlash.Init(Config);
        MuzzleFlashes.Init(Config);
        
        harmony.PatchAll(typeof(Plugin));
        
        Logger.LogMessage($"Plugin {MyPluginInfo.PLUGIN_NAME} has loaded!");
    }

    [HarmonyPatch("M_Gamemode+<>c__DisplayClass79_0, Assembly-CSharp, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "<Finish>g__SubmitToLeaderboards|1"), HarmonyPrefix]
    public static bool SubmitToLeaderboardsPatch()
    {
        if (PumpHoldInput.enabled.Value || FlashlightHoldInput.enabled.Value || BlinkEyeQOL.enabled.Value)
        {
            Logger.LogError("a cooldown value is too low! cheats enabled");
            return false;
        }
        
        return true;
    }
}
