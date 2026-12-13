using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace BobotQOL.FOV;

public class FOVLimiter
{
    public static ConfigEntry<bool> enabled;
    public static ConfigEntry<float> maxFov;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("FOV", "Enable FOV Limit", true, "Allows you to limit how high your fov can go. (Default: True)");
        maxFov = config.Bind("FOV", "FOV Change Limit", 20f, "FOV limit for the FOV limiter to limit your FOV. (This limit is applied as <YourFovSetting> + <Limit>) (Default: 20)");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(FOVLimiter));
    }
    
    [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.SetCameraFov)), HarmonyPrefix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemBlinkEyeLateInitialize(HandItem_BlinkEye __instance, ref float targetFov)
    {
        targetFov = Mathf.Min(targetFov, SettingsManager.settings.playerFOV + maxFov.Value);
    }
}
