using System;
using System.Collections.Generic;
using CTDynamicModMenu.Commands;
using HarmonyLib;

namespace FSCheat.Cheats
{
    internal class OverridePremiumPlusPass : CustomCommand
    {
        public override string Name => "Override Premium Plus Pass";

        public override string Description => "Grants Premium Plus Pass status and records it in the season pass purchase history";

        public override string Format => "/overridepremiumpluspass";
        public override string Category => "Premium Pass";
        public override bool IsToggle => true;
        private static bool isOverriding = true;
        private static List<SeasonDataSO> seasonDataManagers = new List<SeasonDataSO>();
        public override bool IsEnabled
        {
            get => isOverriding;
            set => isOverriding = value;
        }
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        public override void Execute(CommandInput message)
        {
            if (isOverriding)
            {
                foreach (var manager in seasonDataManagers)
                {
                    if (manager == null) continue;
                    try
                    {
                        manager.EnablePremiumPlusPass(saveNonVaultFlags: false);
                        Plugin.logger.LogInfo("Season Pass Premium Plus granted for existing manager");
                    }
                    catch (Exception e)
                    {
                        Plugin.logger.LogError("Error granting Season Pass Premium Plus for existing manager: " + e.Message);
                    }
                }
            }
            Utils.DisplayMessage("Override Premium Plus Pass: " + (isOverriding ? "Enabled" : "Disabled"));
        }

        [HarmonyPatch(typeof(SeasonDataSO), "ImportSaveData")]
        [HarmonyPostfix]
        private static void SeasonPassPremiumPlus(SeasonDataSO __instance)
        {
            seasonDataManagers.Add(__instance);
            if (!isOverriding) return;
            // Don't use SeasonPassDataManager.Instance here: game updates have moved it (2.8.0 turned the class into a
            // MonoSingleton), which makes this patch throw inside the game's season load. ActiveSeason is null-safe and
            // is what EnablePremiumPlusPass needs to record the purchase.
            if (SeasonPassDataManager.ActiveSeason == null)
            {
                Plugin.logger.LogWarning("No active season. Cannot grant Premium Plus Pass.");
                return;
            }
            try
            {
                __instance.EnablePremiumPlusPass(saveNonVaultFlags: false);
                Plugin.logger.LogInfo("Season Pass Premium Plus granted");
            }
            catch (Exception e)
            {
                Plugin.logger.LogError("Error granting Season Pass Premium Plus: " + e.Message);
            }
        }
    }
}