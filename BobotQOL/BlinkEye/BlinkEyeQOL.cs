using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace BobotQOL.BlinkEye;

public class BlinkEyeQOL
{
    public static ConfigEntry<bool> enabled;
    public static GameObject eyeVFX;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Blink Eye & Translocator", "Enable Distance Helper", false, "!! Disables leaderboard submissions !!\nAdd an effect under the blink eye and translocator teleport indicator to help you gauge how far away you're about to teleport.");
        
        if (enabled.Value)
        {
            eyeVFX = Plugin.assetBundle.LoadAsset<GameObject>("BlinkeyeTeleportIndicator");
            Plugin.harmony.PatchAll(typeof(BlinkEyeQOL));
        }
    }
    
    
    [HarmonyPatch(typeof(HandItem_BlinkEye), nameof(HandItem_BlinkEye.Initialize)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemBlinkEyeLateInitialize(HandItem_BlinkEye __instance)
    {
        var vfx = Object.Instantiate(eyeVFX, __instance.blinkTargetEffect.transform);
        var helper = vfx.AddComponent<EyeDepthHelper>();

        helper.orig = __instance.blinkTargetEffect;
        helper.depth = vfx.transform.Find("BlinkTargetEffect").GetComponent<ParticleSystem>();
        helper.mask = __instance.blinkMask;
    }
}
