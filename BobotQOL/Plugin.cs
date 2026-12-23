using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using System.Linq;
using BobotQOL.AmmoPouches;
using BobotQOL.Audio;
using BobotQOL.Audio.Misophonia;
using BobotQOL.BlinkEye;
using BobotQOL.FOV;
using BobotQOL.Information;
using BobotQOL.InputStuff;
using BobotQOL.Photosensitivity;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BobotQOL;

[HarmonyPatch]
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public const string PLUGIN_GUID = "BobotQOL";
    public const string PLUGIN_NAME = "Bobots Qol and Accessibility Tweaks";
    public const string PLUGIN_VERSION = "1.3.0";
    
    public static new ManualLogSource Logger;

    public static AssetBundle assetBundle;
    public static Harmony harmony;
    

    void Awake()
    {
        Logger = base.Logger;
        
        assetBundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Info.Location), "bobotqol"));
        
        harmony = new Harmony(PLUGIN_GUID);

        BlinkEyeQOL.Init(Config);
        FlashlightHoldInput.Init(Config);
        PumpHoldInput.Init(Config);
        InventoryCapacityDisplay.Init(Config);
        FOVLimiter.Init(Config);
        GrenadeFlash.Init(Config);
        MuzzleFlashes.Init(Config);
        Denizens.Init(Config);
        FoodItems.Init(Config);
        ConsumptiveReflex.Init(Config);
        DropAndStash.Init(Config);
        AccurateStaminaDisplay.Init(Config);
        TinnitusSounds.Init(Config);
        InjuriesSounds.Init(Config);
        //AmmoSpiraclesPouches.Init(Config);
        
        //harmony.PatchAll(typeof(Plugin));
        
        SceneManager.sceneLoaded += OnSceneLoad;
        
        Logger.LogMessage($"Plugin {PLUGIN_NAME} has loaded!");
    }
    
   void OnSceneLoad(Scene scene, LoadSceneMode mode)
   {
       if (PumpHoldInput.enabled.Value || FlashlightHoldInput.enabled.Value || BlinkEyeQOL.enabled.Value || AccurateStaminaDisplay.enabled.Value) 
           CL_Leaderboard.WK_Leaderboard_Core.disableLeaderboards = true;
   }

    // [HarmonyPatch("M_Gamemode+<>c__DisplayClass85_0, Assembly-CSharp, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "<Finish>g__SubmitToLeaderboards|1"), HarmonyPrefix]
    // public static bool SubmitToLeaderboardsPatch()
    // {
    //     if (PumpHoldInput.enabled.Value || FlashlightHoldInput.enabled.Value || BlinkEyeQOL.enabled.Value)
    //     {
    //         Logger.LogError("a cooldown value is too low! cheats enabled");
    //         return false;
    //     }
    //     
    //     return true;
    // }
}
