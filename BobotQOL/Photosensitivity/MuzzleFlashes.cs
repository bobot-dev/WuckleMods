using BepInEx.Configuration;
using HarmonyLib;

namespace BobotQOL.Photosensitivity;

public class MuzzleFlashes
{
    public static ConfigEntry<bool> handgun;
    public static ConfigEntry<bool> machinegun;

    
    public static void Init(ConfigFile config)
    {
        handgun = config.Bind("Photosensitivity", "Disable Handgun Muzzle Flash", true, "Disables Handgun's Muzzle Flash.");
        machinegun = config.Bind("Photosensitivity", "Disable Machinegun Muzzle Light", true, "Disables Machinegun's Muzzle Flash.");


        Plugin.harmony.PatchAll(typeof(MuzzleFlashes));
    }
    
    [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.Initialize)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItemShootInitialize(HandItem_Shoot __instance)
    {
        if (machinegun.Value && __instance.gameObject.name.StartsWith("Item_Hands_Machinegun"))
        {
            var effects = __instance.transform.Find("Root_Placement").Find("Effects");
            
            var flare = effects.Find("Effect_Flare").gameObject;
            var light = effects.Find("Gun_Light").gameObject;
            
            flare.SetActive(false);
            light.SetActive(false);
            
            return;
        }
        
        if (handgun.Value && __instance.gameObject.name.StartsWith("Item_Hands_Handgun"))
        {
            var flare = __instance.transform.Find("Root_Placement").Find("Gun_Root_Placement").Find("Item_Hands_Handgun").Find("Effect_Flare").gameObject;
            var light = __instance.transform.Find("Gun_Light").gameObject;
            
            flare.SetActive(false);
            light.SetActive(false);
        }
    }
}
