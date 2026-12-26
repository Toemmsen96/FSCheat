using CTDynamicModMenu.Commands;

namespace FSCheat.Cheats
{
    internal class TriggerAliens : TriggerIncidentCommand
    {
        public override string Name => "Alien Attack";

        public override string Description => "Send aliens to attack the vault door. Group size is set with the Aliens slider (0 = game default, grows with the vault level)";

        public override string Format => "/aliens";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Alien;
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        private static CommandSlider countSlider;
        internal static int AlienCount => countSlider?.IntValue ?? 0;
        protected override int InvaderCount => AlienCount;

        public TriggerAliens()
        {
            countSlider = AddIntSlider("Aliens", 0, 25, 0, "Number of aliens in the group (0 = game default)");
        }
    }
}
