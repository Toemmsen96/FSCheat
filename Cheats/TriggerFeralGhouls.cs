namespace FSCheat.Cheats
{
    internal class TriggerFeralGhouls : TriggerIncidentCommand
    {
        public override string Name => "Feral Ghoul Attack";

        public override string Description => "Send feral ghouls to attack the vault door";

        public override string Format => "/ghouls";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Ghoul;
    }
}
