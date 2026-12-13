using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using static BobotQOL.HoldInput.HoldInputCooldown;

namespace BobotQOL.HoldInput;

public class PumpHoldInput
{
    public static ConfigEntry<bool> enabled;
    public static ConfigEntry<float> holdCooldown;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Pulse Pump", "Enable Hold Input", true, "Makes the pulse pump continue to charge up as if you where spamming the use input while the button is held. (Default: True)");
        holdCooldown = config.Bind("Pulse Pump", "Hold Delay", 0.05f, "Delay between each pump ending and the next one starting (in seconds) when the use input is held. (Default: 0.05)");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(PumpHoldInput));
    }
    
    [HarmonyPatch(typeof(HandItem), nameof(HandItem.Initialize)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItemInitialize(HandItem __instance)
    {
        if (__instance is HandItem_Buff { buffMethod: HandItem_Buff.BuffMethod.ChargePump } && !cooldownControllers.TryGetValue(__instance, out _))
        {
            var cooldown = __instance.gameObject.AddComponent<HoldInputCooldown>();
            
            cooldown.item = __instance;
            if (!cooldownControllers.TryAdd(__instance, cooldown))
            {
                Debug.LogError($"Failed to add {__instance} to cooldownControllers!");
            }
        }
    }
    

    [HarmonyPatch(typeof(HandItem_Buff), nameof(HandItem_Buff.Use)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemBuffUse(HandItem_Buff __instance)
    {
        if (__instance.buffMethod == HandItem_Buff.BuffMethod.ChargePump && cooldownControllers.TryGetValue(__instance, out var cooldown))
        {
            cooldown.held = true;
            cooldown.cooldown = holdCooldown.Value + __instance.pumpRate;
        }
    }
    
    [HarmonyPatch(typeof(HandItem), nameof(HandItem.StopUse)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItemStopUse(HandItem __instance)
    {
        if (__instance is HandItem_Buff { buffMethod: HandItem_Buff.BuffMethod.ChargePump } && cooldownControllers.TryGetValue(__instance, out var cooldown))
        {
            cooldown.held = false;
        }
    }
    
    [HarmonyPatch(typeof(HandItem_Buff), nameof(HandItem_Buff.Update)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemBuffUpdate(HandItem_Buff __instance)
    {
        if (__instance.pumpTimer > 0f || __instance.buffMethod != HandItem_Buff.BuffMethod.ChargePump)
            return;
        
        if (cooldownControllers.TryGetValue(__instance, out var cooldown) && cooldown.held && cooldown.cooldown <= 0f)
        {
            __instance.Pump();
            cooldown.cooldown = holdCooldown.Value + __instance.pumpRate;
        }
    }
    
    // [HarmonyPatch(typeof(HandItem_Buff), nameof(HandItem_Buff.Pump)), HarmonyPrefix, HarmonyWrapSafe]
    // // ReSharper disable once InconsistentNaming
    // public static void ItemBuffPump(HandItem_Buff __instance)
    // {
    //     if (cooldownControllers.TryGetValue(__instance, out var cooldown))
    //     {
    //         cooldown.cooldown = holdCooldown.Value + __instance.pumpRate;
    //     }
    // }
}
