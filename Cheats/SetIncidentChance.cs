using CTDynamicModMenu.Commands;

namespace FSCheat.Cheats
{
    internal class SetIncidentChance : CustomCommand
    {
        public override string Name => "Set Incident Chance";

        public override string Description => "Set the random incident chance percentage (0-100), same as the Chance slider of /overrideincidentchance";
        public override string Format => "/setincidentchance <percent>";
        public override string Category => "Rooms";
        public override bool IsToggle => false;

        public override void Execute(CommandInput message)
        {
            if (message.Args.Count < 1)
            {
                Utils.DisplayMessage("Usage: /setincidentchance <percent>");
                return;
            }

            if (!float.TryParse(message.Args[0], out float percent))
            {
                Utils.DisplayMessage("Invalid amount. Please enter a valid number.");
                return;
            }

            OverrideIncidentChance.SetIncidentChancePercent(percent);
            Utils.DisplayMessage($"Incident chance set to {OverrideIncidentChance.incidentChancePercent}%");
        }
    }
}
