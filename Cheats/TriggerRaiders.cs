using CTDynamicModMenu.Commands;

namespace FSCheat.Cheats
{
    internal class TriggerRaiders : TriggerIncidentCommand
    {
        public override string Name => "Raider Attack";

        public override string Description => "Send a group of raiders to attack the vault door. Group size is set with the Raiders slider (0 = game default, based on vault level)";

        public override string Format => "/raiders";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Raiders;
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        private static CommandSlider countSlider;
        internal static int RaiderCount => countSlider?.IntValue ?? 0;
        protected override int InvaderCount => RaiderCount;

        public TriggerRaiders()
        {
            countSlider = AddIntSlider("Raiders", 0, 25, 0, "Number of raiders in the group (0 = game default, based on vault level)");
        }
    }
}
