using CTDynamicModMenu.Commands;
using HarmonyLib;

namespace FSCheat.Cheats
{
    internal class OverrideIncidentChance : CustomCommand
    {
        public override string Name => "Override Incident Chance";

        public override string Description => "Toggle to override the chance of a random incident (fire, infestation, raiders, etc.) occurring, set the value with the Chance slider or /setincidentchance";

        public override string Format => "/overrideincidentchance";
        public override string Category => "Rooms";
        public override bool IsToggle => true;
        public static bool overrideOn { get; private set; } = false;
        public override bool IsEnabled
        {
            get => overrideOn;
            set => overrideOn = value;
        }
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;
        private static OverrideIncidentChance instance;
        private static CommandSlider chanceSlider;
        public static float incidentChancePercent => chanceSlider?.Value ?? 0f;

        public OverrideIncidentChance()
        {
            instance = this;
            chanceSlider = AddSlider("Chance %", 0f, 100f, 0f, 0.5f, "Random incident chance percentage (0 = never, 100 = always)");
        }

        internal static void SetIncidentChancePercent(float percent)
        {
            chanceSlider.Value = percent;
            instance.SaveConfig();
        }

        public override void Execute(CommandInput message)
        {
            Utils.DisplayMessage("Override Incident Chance: " + (overrideOn ? "Enabled" : "Disabled") + $" (currently set to {incidentChancePercent}%)");
        }

        // GetEmergencyChance() returns the threshold (0..1) a random roll must beat each check to start
        // a random incident. Overriding it lets us set the likelihood directly (0 = never, 100 = always).
        [HarmonyPatch(typeof(VaultEmergencyState), "GetEmergencyChance")]
        [HarmonyPostfix]
        private static void GetEmergencyChancePostfix(ref float __result)
        {
            if (!overrideOn) return;
            __result = incidentChancePercent / 100f;
        }

        // GetRushData().DisasterChance drives the odds shown/used when rushing a room. Override it too
        // so the value set via /setincidentchance is reflected on the Activate Rush window as well.
        [HarmonyPatch(typeof(ProductionRoom), "GetRushData")]
        [HarmonyPostfix]
        private static void GetRushDataPostfix(ref RoomRushData __result)
        {
            if (!overrideOn) return;
            __result.DisasterChance = incidentChancePercent / 100f;
        }
    }
}
