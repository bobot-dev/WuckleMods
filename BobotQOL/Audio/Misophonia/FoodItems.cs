using System;
using BepInEx.Configuration;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;

namespace BobotQOL.Audio.Misophonia;

public static class FoodItems
{
    public static ConfigEntry<bool> disableFoodEatingSound;

    public static void Init(ConfigFile config)
    {
        disableFoodEatingSound = config.Bind("Misophonia", "Disable Item Eating Sounds", false, $"Disables the sounds that play when you eat/drink an item.");
        
        if (disableFoodEatingSound.Value)
            Plugin.harmony.PatchAll(typeof(FoodItems));
    }

    [HarmonyPatch(typeof(HandItem_Food), nameof(HandItem_Food.Initialize)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItem_FoodInitialize(HandItem_Food __instance)
    {
        if (!__instance.used && __instance.anim && __instance.item.itemTags.Contains("food") && __instance.anim.TryGetComponent(out AudioSource audioSource))
        {
            audioSource.volume = 0;
        }
    }
    
    [HarmonyPatch(typeof(HandItem_Buff), nameof(HandItem_Buff.StartBuff)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void DenizenEaterExecuteIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
        
            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<HandItem_Buff>(nameof(HandItem_Buff.audioClip)),
                    x => x.MatchLdarg(0)
                ))
            {
                throw new Exception("IL Error: \"HandItem_Buff.audioClip\" TryGotoNext has failed!");
            }

            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate(HandleCheck);
            c.Emit(OpCodes.Brtrue, label);
        
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCall<AudioManager>(nameof(AudioManager.PlaySound))))
            {
                Plugin.Logger.LogError("IL Error: \"AudioManager.PlaySound\" TryGotoNext has failed!");
                return;
            }
            c.MarkLabel(label);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            throw;
        }
    }
    
    static bool HandleCheck(HandItem_Buff self)
    {
        return self.item.itemTags.Contains("food");
    }
}
