using System;
using BepInEx.Configuration;
using HarmonyLib;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.Utils;
using TMPro;
using UnityEngine;

namespace BobotQOL.Information;

public class AccurateStaminaDisplay
{
    public static ConfigEntry<bool> enabled;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Information", "Accurate Hand Stamina", false, "!! Disables leaderboard submissions !!\nMakes the stamina display on your hands account for stamina increases/decreases.");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(AccurateStaminaDisplay));
    }
    

    [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.HandAnimation)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ENT_PlayerHandAnimation(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);


            for (int i = 0; i < 2; i++)
            {
                var skipLabel = c.DefineLabel();
            
                if (!c.TryGotoNext(MoveType.Before,
                        x => x.MatchLdarg(0),
                        x => x.MatchLdfld<ENT_Player>(nameof(ENT_Player.gripStrengthTimer))
                    ))
                {
                    throw new Exception("IL Error: Pre \"gripStrengthTimer\" TryGotoNext has failed!");
                }
            
                c.Emit(OpCodes.Br, skipLabel);

                if (!c.TryGotoNext(MoveType.After, x => x.MatchLdfld<ENT_Player>(nameof(ENT_Player.gripStrengthTimer))))
                {
                    throw new Exception("IL Error: Post \"gripStrengthTimer\" TryGotoNext has failed!");
                }
            
            
                c.Emit(OpCodes.Pop);
            
                c.MarkLabel(skipLabel);
                c.MoveAfterLabels();

                c.Emit(OpCodes.Ldarg_0);
                c.Emit(OpCodes.Ldarg_1);
                c.EmitDelegate<Func<ENT_Player, ENT_Player.Hand, float>>(((player, curHand) => player.GetCurrentGripStrengthTimer(curHand.id)));
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.Actions)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ENT_PlayerActions(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var skipLabel = c.DefineLabel();


            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<ENT_Player>(nameof(ENT_Player.gripStrengthTimer))
                ))
            {
                throw new Exception("IL Error: Pre \"gripStrengthTimer\" TryGotoNext has failed!");
            }
            
            c.Emit(OpCodes.Br, skipLabel);

            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdfld<ENT_Player>(nameof(ENT_Player.gripStrengthTimer))))
            {
                throw new Exception("IL Error: Post \"gripStrengthTimer\" TryGotoNext has failed!");
            }
            
            
            c.Emit(OpCodes.Pop);
            
            c.MarkLabel(skipLabel);
            c.MoveAfterLabels();

            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<ENT_Player, float>>(((player) =>
            {
                float gripStrength = 0f;
                int count = 0;
                foreach (var hand in player.hands)
                {
                    gripStrength += player.GetCurrentGripStrengthTimer(count);
                    count++;
                }
                if (count == 0)
                {
                    return player.gripStrengthTimer;
                }
                return gripStrength / count;
            }));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HarmonyPatch(typeof(Hand_Base), nameof(Hand_Base.LateUpdate)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void Hand_BaseLateUpdateIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var skipLabel = c.DefineLabel();
            FieldReference field = null;

            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<Hand_Base>(nameof(Hand_Base.hand)),
                    x => x.MatchCallOrCallvirt<ENT_Player.Hand>(nameof(ENT_Player.Hand.GetPlayer)),
                    x => x.MatchLdfld(out field)
                ))
            {
                throw new Exception("IL Error: \"GetPlayer().gripStrengthTimer\" TryGotoNext has failed!");
            }
            
            c.Emit(OpCodes.Br, skipLabel);

            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdfld(field)))
            {
                throw new Exception("IL Error: \"gripStrengthTimer\" TryGotoNext has failed!");
            }
            
            
            c.Emit(OpCodes.Pop);
            
            c.MarkLabel(skipLabel);
            c.MoveAfterLabels();

            c.Emit(OpCodes.Ldarg_0);
            c.Emit(OpCodes.Ldfld, AccessTools.Field(typeof(Hand_Base), nameof(Hand_Base.hand)));
            c.Emit(OpCodes.Callvirt, AccessTools.Method(typeof(ENT_Player.Hand), nameof(ENT_Player.Hand.GetPlayer)));
            c.Emit(OpCodes.Ldloc_1);
            c.EmitDelegate<Func<ENT_Player, int, float>>(((player, index) => player.GetCurrentGripStrengthTimer(index)));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
