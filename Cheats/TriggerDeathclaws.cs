using CTDynamicModMenu.Commands;

namespace FSCheat.Cheats
{
    internal class TriggerDeathclaws : TriggerIncidentCommand
    {
        public override string Name => "Deathclaw Attack";

        public override string Description => "Send deathclaws to break through the vault door. Group size is set with the Deathclaws slider (game default is 3)";

        public override string Format => "/deathclaws";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Deathclaw;
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        private static CommandSlider countSlider;
        internal static int DeathclawCount => countSlider?.IntValue ?? 3;
        protected override int InvaderCount => DeathclawCount;

        public TriggerDeathclaws()
        {
            countSlider = AddIntSlider("Deathclaws", 1, 15, 3, "Number of deathclaws in the group (game default: 3)");
        }
    }
}
