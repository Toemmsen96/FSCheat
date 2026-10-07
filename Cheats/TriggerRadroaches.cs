namespace FSCheat.Cheats
{
    internal class TriggerRadroaches : TriggerIncidentCommand
    {
        public override string Name => "Radroach Infestation";

        public override string Description => "Start a radroach infestation. Starts in the selected room (zoomed in or highlighted), otherwise in a random room. Use '/radroaches random' to always pick a random room";

        public override string Format => "/radroaches";
        protected override ERoomEmergencyMode Mode => ERoomEmergencyMode.Radroach;
    }
}
