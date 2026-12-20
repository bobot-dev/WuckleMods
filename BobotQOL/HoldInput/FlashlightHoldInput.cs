using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using static BobotQOL.HoldInput.HoldInputCooldown;

namespace BobotQOL.HoldInput;

public class FlashlightHoldInput
{
    public static ConfigEntry<bool> enabled;
    public static ConfigEntry<float> holdCooldown;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Flashlight", "Enable Hold Input", false, "!! Disables leaderboard submissions !!\nMakes the flashlight continue to charge up as if you where spamming the use input while the button is held.");
        holdCooldown = config.Bind("Flashlight", "Flashlight Hold Delay", 0.18f, "Delay between each pump ending and the next one starting (in seconds) when the use input is held.");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(FlashlightHoldInput));
    }
    
    [HarmonyPatch(typeof(HandItem_Flashlight), nameof(HandItem_Flashlight.Initialize)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemFlashlightInitialize(HandItem_Flashlight __instance)
    {
        if (!cooldownControllers.TryGetValue(__instance, out _))
        {
            var cooldown = __instance.gameObject.AddComponent<HoldInputCooldown>();

            cooldown.item = __instance;
            if (!cooldownControllers.TryAdd(__instance, cooldown))
            {
                Plugin.Logger.LogError($"Failed to add {__instance} to cooldownControllers!");
            }
        }
    }
    
    [HarmonyPatch(typeof(HandItem_Flashlight), nameof(HandItem_Flashlight.Use)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemFlashlightUse(HandItem_Flashlight __instance)
    {
        if (cooldownControllers.TryGetValue(__instance, out var cooldown))
        {
            cooldown.held = true;
        }
    }
        
    [HarmonyPatch(typeof(HandItem), nameof(HandItem.StopUse)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItemStopUse(HandItem __instance)
    {
        if (__instance is HandItem_Flashlight && cooldownControllers.TryGetValue(__instance, out var cooldown))
        {
            cooldown.held = false;
        }
    }
    
    [HarmonyPatch(typeof(HandItem_Flashlight), nameof(HandItem_Flashlight.Update)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemFlashlightUpdate(HandItem_Flashlight __instance)
    {
        if (!__instance.inUse && cooldownControllers.TryGetValue(__instance, out var cooldown) && cooldown.held && cooldown.cooldown <= 0f)
        {
            __instance.anim.SetTrigger("pump");
            __instance.inUse = true;
        }
    }
    
    [HarmonyPatch(typeof(HandItem_Flashlight), nameof(HandItem_Flashlight.Finish)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemFlashlightFinish(HandItem_Flashlight __instance)
    {
        if (cooldownControllers.TryGetValue(__instance, out var cooldown))
        {
            cooldown.cooldown = holdCooldown.Value;
        }
    }
}
