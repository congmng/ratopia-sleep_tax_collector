using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;

namespace SleepTaxCollector
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class SleepTaxCollectorPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "local.ratopia.sleeptaxcollector";
        public const string PluginName = "Sleep Tax Collector";
        public const string PluginVersion = "1.0.0";

        internal static SleepTaxCollectorPlugin Instance { get; private set; }
        internal static readonly HashSet<int> TaxedThisSleep = new HashSet<int>();

        private Harmony _harmony;

        private void Awake()
        {
            Instance = this;
            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll();
            Logger.LogInfo($"{PluginName} {PluginVersion} loaded.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
            TaxedThisSleep.Clear();
        }

        internal static void LogWarning(Exception ex)
        {
            Instance?.Logger.LogWarning(ex);
        }
    }

    [HarmonyPatch(typeof(T_Citizen), nameof(T_Citizen.ImFatigueSet))]
    internal static class T_Citizen_ImFatigueSet_Patch
    {
        private static void Postfix(T_Citizen __instance, int _num)
        {
            try
            {
                if (_num != 2 || __instance == null)
                {
                    return;
                }

                if (SleepTaxCollectorPlugin.TaxedThisSleep.Contains(__instance.m_ID))
                {
                    return;
                }

                if (!IsOwnBedSleep(__instance))
                {
                    return;
                }

                if (__instance.GetAllTaxValue() <= 0f)
                {
                    return;
                }

                float collected = GameMgr.Instance._PolicyUI.TaxExecution(__instance, _effect: true);
                if (collected > 0f)
                {
                    SleepTaxCollectorPlugin.TaxedThisSleep.Add(__instance.m_ID);
                }
            }
            catch (Exception ex)
            {
                SleepTaxCollectorPlugin.LogWarning(ex);
            }
        }

        private static bool IsOwnBedSleep(T_Citizen citizen)
        {
            if (citizen.m_Home == null || !citizen.IsHome)
            {
                return false;
            }

            if (!citizen.m_Home.IsMyMaster(citizen))
            {
                return false;
            }

            if (citizen.m_Home.IsGuestUse)
            {
                return false;
            }

            if (citizen.m_Home.m_BuildState != BuildState.Basic)
            {
                return false;
            }

            return citizen.m_ImFatigue == 2;
        }
    }

    [HarmonyPatch(typeof(T_Citizen), nameof(T_Citizen.UnSleep))]
    internal static class T_Citizen_UnSleep_Patch
    {
        private static void Prefix(T_Citizen __instance)
        {
            if (__instance != null)
            {
                SleepTaxCollectorPlugin.TaxedThisSleep.Remove(__instance.m_ID);
            }
        }
    }
}
