using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using UnityEngine;

namespace BobotsPerkMod;

[HarmonyPatch]
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public const string PLUGIN_GUID = "BobotsPerkMod";
    public const string PLUGIN_NAME = "Bobots Perks";
    public const string PLUGIN_VERSION = "1.0.0";
    
    public static new ManualLogSource Logger;

    public static AssetBundle assetBundle;
    public static Harmony harmony;
    

    //ENT_Player.GetPlayer().HasPerk("Perk_U_OversizedBag");
    
    void Awake()
    {
        Logger = base.Logger;
        
        assetBundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Info.Location), "bobot-perkmod"));
        
        harmony = new Harmony(PLUGIN_GUID);
        harmony.PatchAll(typeof(Plugin));
        
        Logger.LogMessage($"Plugin {PLUGIN_NAME} has loaded!");
    }

    [HarmonyPatch("M_Gamemode+<>c__DisplayClass79_0, Assembly-CSharp, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", "<Finish>g__SubmitToLeaderboards|1"), HarmonyPrefix]
    public static bool SubmitToLeaderboardsPatch()
    {
        Logger.LogError("blocked submission!");
        return false;
    }
    
    [HarmonyPatch(typeof(CL_AssetManager), "InitializeAssetManager"), HarmonyPostfix, HarmonyWrapSafe]
    public static void AssetEntry(CL_AssetManager __instance)
    {
        WKAssetDatabase baseAssetDatabase = CL_AssetManager.GetBaseAssetDatabase();
        foreach (Perk item in assetBundle.LoadAllAssets<Perk>())
        {
            if (!baseAssetDatabase.perkAssets.Contains(item))
            {
                baseAssetDatabase.perkAssets.Add(item);
            }
        }
        CL_AssetManager.RefreshDatabaseList();
    }
}
