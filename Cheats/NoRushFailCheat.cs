using CTDynamicModMenu.Commands;
using HarmonyLib;

namespace FSCheat.Cheats
{
    internal class NoRushFailCheat : CustomCommand
    {
        public override string Name => "No Rush Fail";

        public override string Description => "Toggle to make rushing rooms always succeed, so you can never trigger an incident";

        public override string Format => "/norushfail";
        public override string Category => "Rooms";
        public override bool IsToggle => true;
        private static bool isEnabled = false;
        public override bool IsEnabled
        {
            get => isEnabled;
            set
            {
                isEnabled = value;
                ProductionRoom.CheatRushAlwaysSucceeds = value;
            }
        }
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        public override void Execute(CommandInput message)
        {
            Utils.DisplayMessage("No Rush Fail: " + (isEnabled ? "Enabled" : "Disabled"));
        }

        // The rush window's chance label normally shows the real disaster chance, which would be
        // misleading while the cheat forces every rush to succeed. Override it to reflect that.
        [HarmonyPatch(typeof(RushWindow), "UpdateChance")]
        [HarmonyPostfix]
        private static void UpdateChancePostfix(RushWindow __instance)
        {
            if (!isEnabled) return;
            __instance.m_chanceLabel.text = "wont fail";
        }
    }
}
