using CTDynamicModMenu.Commands;

namespace FSCheat.Cheats
{
    internal class SetIncidentChance : CustomCommand
    {
        public override string Name => "Set Incident Chance";

        public override string Description => "Set the random incident chance percentage (0-100), needs to be used with /overrideincidentchance";
        public override string Format => "/setincidentchance <percent>";
        public override string Category => "Rooms";
        public override bool IsToggle => false;
        public override bool HasConfig => true;
        public override bool PersistConfig => true;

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

            percent = UnityEngine.Mathf.Clamp(percent, 0f, 100f);
            OverrideIncidentChance.incidentChancePercent = percent;
            SaveCustomConfig();
            Utils.DisplayMessage($"Incident chance set to {percent}%");
        }

        public override void LoadCustomConfig()
        {
            OverrideIncidentChance.incidentChancePercent = CTDynamicModMenu.CTDynamicModMenu.Instance.Config.Bind<float>(
                "Command Settings",
                $"{Name}: IncidentChancePercent",
                OverrideIncidentChance.incidentChancePercent,
                "Random incident chance percentage"
            ).Value;
        }
        public override void SaveCustomConfig()
        {
            CTDynamicModMenu.CTDynamicModMenu.Instance.Config.Bind<float>(
                "Command Settings",
                $"{Name}: IncidentChancePercent",
                OverrideIncidentChance.incidentChancePercent,
                "Random incident chance percentage"
            ).Value = OverrideIncidentChance.incidentChancePercent;
        }
    }
}
