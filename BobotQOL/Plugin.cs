using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using BobotQOL.BlinkEye;
using BobotQOL.FOV;
using BobotQOL.HoldInput;
using BobotQOL.InventoryCapacity;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BobotQOL;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public static new ManualLogSource Logger;

    public static AssetBundle assetBundle;
    public static Harmony harmony;
    

    private void Awake()
    {
        Logger = base.Logger;
        
        assetBundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Info.Location), "bobotqol"));
        
        harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        BlinkEyeQOL.Init(Config);
        FlashlightHoldInput.Init(Config);
        PumpHoldInput.Init(Config);
        InventoryCapacityDisplay.Init(Config);
        FOVLimiter.Init(Config);
        
        SceneManager.sceneLoaded += OnSceneLoad;
        Logger.LogMessage($"Plugin {MyPluginInfo.PLUGIN_NAME} has loaded!");
    }
    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Game-Main") //If the scene isnt Game-Main (where normal gameplay takes place, aside from Playground and Tutorial and Menu and some others)
        {
            return;
        }
        CommandConsole.hasCheated = true;
    }
}
