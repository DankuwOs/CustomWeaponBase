using HarmonyLib;
using UnityEngine;

namespace CustomWeaponBase.Patches;

[HarmonyPatch(typeof(VTResources))]
public class Patch_VTResources
{
    [HarmonyPatch(nameof(VTResources.FinallyLoadExtVehicle))]
    [HarmonyPostfix]
    public static void P_FinallyLoadExtVehicle(string prefabName)
    {
        Main.instance.CheckVehicleListChanged();
    }
    
    [HarmonyPatch(nameof(VTResources.FinallyLoadExtVehicleAsync))]
    [HarmonyPostfix]
    public static void P_FinallyLoadExtVehicleAsync(AsyncOpStatus __result, string prefabName)
    {
        Debug.Log($"[CWB INFO]: Started loading '{prefabName}', waiting for it to finish before refreshing packs.");
        Main.LoadingVehicles.Add(__result);
        
        __result.OnFinished += () =>
        {
            Debug.Log($"[CWB INFO]: Finished Loading '{prefabName}'");
            Main.LoadingVehicles.Remove(__result);
        };
        Main.instance.CheckVehicleListChanged();
    }
    
}