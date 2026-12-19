using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

namespace CursedRun;

[BepInPlugin("Tjatja.powerfantasymods.CursedRun", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    static ConfigEntry<bool> modEnabled;
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        modEnabled = Config.Bind("General", "Enabled", true, "Is the mod enabled?");
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        if (modEnabled.Value)
        {
            Harmony.CreateAndPatchAll(typeof(Plugin));
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} enabled!");
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(WebsiteLeaderboardClient), "IsWebsiteSubmissionAllowed")]
    public static bool WebsiteLeaderboardClient_IsWebsiteSubmissionAllowed(ref bool __result)
    {
        __result = false;
        return false;
    }


    [HarmonyPrefix]
    [HarmonyPatch(typeof(AchievementManager), "IsAlphaBuildActive")]
    public static bool AchievementManager_IsAlphaBuildActive(ref bool __result)
    {
        __result = true;
        return false;
    }
    [HarmonyPrefix]
    [HarmonyPatch(typeof(SteamLeaderboardManager), "IsAlphaBuildActive")]
    public static bool SteamLeaderboardManager_IsAlphaBuildActive(ref bool __result)
    {
        __result = true;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(SpawnManager), "AddEnemy")]
    public static bool SpawnManager_AddEnemy(GameObject _newEnemy)
    {
        if (_newEnemy.GetName().Contains("Ambuster")|| _newEnemy.GetName().Contains("Alien Sniper"))
        {
            return true;
        }
        System.Random rnd = new System.Random();
        int type = rnd.Next(1, 8);
        bool useLiveStackCount = true;
        switch (type)
        {
            case 1:
                MapMods.Instance.asteroids++;
                break;
            case 2:
                MapMods.Instance.bladeTraps++;
                break;
            case 3:
                MapMods.Instance.observers++;
                break;
            case 4:
                MapMods.Instance.serpents++;
                break;
            case 5:
                MapMods.Instance.nightmareWorms++;
                break;
            case 6:
                if(MapMods.Instance.ambusters == 0)
                {
                    MapMods.Instance.ambusters++;
                    SpawnManager.Instance.StartStackedAdditionalSpawns("Ambuster", 300, MapMods.Instance.ambusters, false, true, useLiveStackCount ? (() => MapMods.Instance.ambusters) : null);
                }
                else
                {
                    MapMods.Instance.ambusters++;
                }
                break;
            case 7:
            case 8:
                if (MapMods.Instance.alienSnipers == 0)
                {
                    MapMods.Instance.alienSnipers++;
                    SpawnManager.Instance.StartStackedAdditionalSpawns("Alien Sniper", 300, MapMods.Instance.alienSnipers, false, true, useLiveStackCount ? (() => MapMods.Instance.alienSnipers) : null);
                }
                else
                {
                    MapMods.Instance.alienSnipers++;
                }
                break;
        }
        MapMods.Instance.RestoreLegacyObjectCurseProgression();
        CurseSpawnDirector.Instance.RefreshPersistentMapCurses();
        return true;
    }
}
