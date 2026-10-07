namespace FSCheat.Cheats
{
    internal class TriggerMolerats : TriggerIncidentCommand
    {
        public override string Name => "Mole Rat Infestation";

        public override string Description => "Start a mole rat infestation. Starts in the selected room (zoomed in or highlighted), otherwise in a random room at the edge of the vault like the game does. Use '/molerats random' to always pick a random room";

        public override string Format => "/molerats";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Molerat;
    }
}
