using BepInEx.Configuration;
using HarmonyLib;
using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;

namespace BobotQOL.Photosensitivity;

public class GrenadeFlash
{
    public static ConfigEntry<bool> warningFlash;
    public static ConfigEntry<bool> topLight;

    
    public static void Init(ConfigFile config)
    {
        warningFlash = config.Bind("Photosensitivity", "Disable Grenade Warning Flash", true, "Disables the flash warning when you're near an active grenade.");
        topLight = config.Bind("Photosensitivity", "Disable Grenade Red Flashing Light", true, "Makes the red light on top of grenades not flash.");


        Plugin.harmony.PatchAll(typeof(GrenadeFlash));
    }
    
    [HarmonyPatch(typeof(ItemExecutionModule_Grenade), nameof(ItemExecutionModule_Grenade.Execute)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void GrenadeExecuteIL(ILContext il)
    {
        var c = new ILCursor(il);
        ILLabel label = null;
        
        if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdfld<ItemExecutionModule_Grenade>(nameof(ItemExecutionModule_Grenade.playerProximityAlertDistance)),
                x => x.MatchBgeUn(out label)
                ))
        {
            Plugin.Logger.LogError("IL Error: \"playerProximityAlertDistance\" TryGotoNext has failed!");
            return;
        }
        
        c.EmitDelegate(() => warningFlash.Value);
        c.Emit(OpCodes.Brtrue, label);
        
    }
    
    [HarmonyPatch(typeof(ItemExecutionModule_Grenade), nameof(ItemExecutionModule_Grenade.Execute)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ItemExecutionModule_GrenadeExecute(ItemExecutionModule_Grenade __instance)
    {
        if (__instance.active && __instance.runningLight && topLight.Value)
        {
            __instance.runningLight.offTime = 0;
        }
    }
    
    
    [HarmonyPatch(typeof(HandItem_Shoot_Grenade), nameof(HandItem_Shoot_Grenade.Update)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItemShootGrenadeUpdate(HandItem_Shoot_Grenade __instance)
    {
        if (__instance.grenadeModule != null && topLight.Value)
        {
            __instance.flare.color = __instance.grenadeModule.active ? Color.red : Color.clear;
        }
    }
}
