using System;
using BepInEx.Configuration;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace BobotQOL.Audio.Misophonia;

public class Denizens
{
    public static ConfigEntry<bool> disableEatSound;
    public static ConfigEntry<bool> disableHookEatSound;
    
    public static void Init(ConfigFile config)
    {
        disableEatSound = config.Bind("Misophonia", "Disable Woolly Hopper Eating Sounds", false, "Disables the sound that plays when a Woolly Hopper eats an item.");
        disableHookEatSound = config.Bind("Misophonia", "Disable Barnacle Hook Eating Sounds", false, "Disables the sound that plays when the Barnacle Hook eats an item.");
        
        Plugin.harmony.PatchAll(typeof(Denizens));
    }
    
    [HarmonyPatch(typeof(HandItem_GrapplingHook), nameof(HandItem_GrapplingHook.Grapple)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItem_GrapplingHookGrappleIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            
            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<HandItem_GrapplingHook>(nameof(HandItem_GrapplingHook.clipHandler)),
                    x => x.MatchLdstr("grapple:eat"),
                    x => x.MatchCallOrCallvirt<UT_AudioClipHandler>(nameof(UT_AudioClipHandler.PlaySound))
                ))
            {
                throw new Exception("IL Error: \"grapple:eat\" TryGotoNext has failed!");
            }
        
            c.EmitDelegate(() => disableHookEatSound.Value);
            c.Emit(OpCodes.Brtrue, label);
        
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCallOrCallvirt<UT_AudioClipHandler>(nameof(UT_AudioClipHandler.PlaySound))))
            {
                Plugin.Logger.LogError("IL Error: \"UT_AudioClipHandler.PlaySound\" TryGotoNext has failed!");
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
    
    [HarmonyPatch(typeof(ItemExecutionModule_Denizen_Eater), nameof(ItemExecutionModule_Denizen_Eater.Execute)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void DenizenEaterExecuteIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
        
            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<ItemExecutionModule_Denizen_Eater>(nameof(ItemExecutionModule_Denizen_Eater.eatSounds))
                ))
            {
                throw new Exception("IL Error: \"eatSounds\" TryGotoNext has failed!");
            }
        
            c.EmitDelegate(() => disableEatSound.Value);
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
}
