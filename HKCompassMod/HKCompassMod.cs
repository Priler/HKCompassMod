using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;


[BepInPlugin("com.priler.hkcompassmod", "HK Compass Mod", "1.0.1")]
public class HKCompassMod : BaseUnityPlugin
{
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("Plugin loaded and initialized.");

        Harmony.CreateAndPatchAll(typeof(HKCompassMod), null);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameMap), "PositionCompass")]
    private static void PositionCompassPostfix(GameMap __instance, bool posShade)
    {
        var tInst = Traverse.Create(__instance);
        var tDisplayingCompass = tInst.Field("displayingCompass");
        var tPlayerData = tInst.Field("pd").GetValue<PlayerData>();

        if (tPlayerData.gotCharm_2)
        {
            if (!playerDied)
                tDisplayingCompass.SetValue(true); // if we have Wayward Charm in our inventory, then it just works
            else
                playerDied = false;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameMap), "CloseQuickMap")]
    private static void CloseQuickMapPostfix(GameMap __instance)
    {
        var tInst = Traverse.Create(__instance);
        var tDisplayingCompass = tInst.Field("displayingCompass");
        var tPlayerData = tInst.Field("pd").GetValue<PlayerData>();

        tDisplayingCompass.SetValue(false);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameMap), "DisableMarkers")]
    private static void DisableMarkersPostfix(GameMap __instance)
    {
        var tInst = Traverse.Create(__instance);
        var tDisplayingCompass = tInst.Field("displayingCompass");
        var tPlayerData = tInst.Field("pd").GetValue<PlayerData>();

        tDisplayingCompass.SetValue(false);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(HeroController), "Die")]
    private static void DiePrefix(HeroController __instance)
    {
        playerDied = true;
    }

    static bool playerDied = false;
    internal new static ManualLogSource Logger;
}