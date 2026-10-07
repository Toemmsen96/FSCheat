namespace FSCheat.Cheats
{
    internal class TriggerRadscorpions : TriggerIncidentCommand
    {
        public override string Name => "Radscorpion Attack";

        public override string Description => "Start a radscorpion attack. Starts in the selected room (zoomed in or highlighted), otherwise in a random room. Use '/radscorpions random' to always pick a random room";

        public override string Format => "/radscorpions";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Radscorpion;
    }
}
