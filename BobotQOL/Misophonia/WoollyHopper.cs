using System;
using BepInEx.Configuration;
using BobotQOL.Photosensitivity;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace BobotQOL.Misophonia;

public class WoollyHopper
{
    public static ConfigEntry<bool> disableEatSound;
    
    public static void Init(ConfigFile config)
    {
        disableEatSound = config.Bind("Misophonia", "Disable Woolly Hopper Eating Sounds", false, "Disables the sound that plays when a Woolly Hopper eats an item.");
        
        Plugin.harmony.PatchAll(typeof(WoollyHopper));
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
