namespace FSCheat.Cheats
{
    internal class TriggerFire : TriggerIncidentCommand
    {
        public override string Name => "Start Fire";

        public override string Description => "Start a fire. Starts in the selected room (zoomed in or highlighted), otherwise in a random room. Use '/fire random' to always pick a random room";

        public override string Format => "/fire";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Fire;
    }
}
