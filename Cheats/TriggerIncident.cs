using System;
using CTDynamicModMenu.Commands;

namespace FSCheat.Cheats
{
    internal class TriggerIncident : CustomCommand
    {
        public override string Name => "Trigger Incident";

        public override string Description => "Start any incident by name: " + EventManager.TypeList + ". Add 'random' to ignore the selected room. Raider/deathclaw/alien group sizes come from their sliders. Season-only enemies (securitrons, enclave, synths) only work in season vaults";

        public override string Format => "/incident <type> [random]";
        public override string Category => EventManager.Category;
        public override bool IsToggle => false;

        public override void Execute(CommandInput message)
        {
            if (message == null || message.Args.Count < 1)
            {
                Utils.DisplayMessage("Usage: /incident <type> [random]. Types: " + EventManager.TypeList);
                return;
            }

            if (!EventManager.TryParseType(message.Args[0], out ERoomEmergencyMode mode))
            {
                Utils.DisplayError($"Unknown incident type '{message.Args[0]}'. Types: " + EventManager.TypeList);
                return;
            }

            bool forceRandom = message.Args.Exists(a => string.Equals(a, "random", StringComparison.OrdinalIgnoreCase));
            int count = 0;
            if (mode == ERoomEmergencyMode.Raiders) count = TriggerRaiders.RaiderCount;
            else if (mode == ERoomEmergencyMode.Deathclaw) count = TriggerDeathclaws.DeathclawCount;
            else if (mode == ERoomEmergencyMode.Alien) count = TriggerAliens.AlienCount;

            EventManager.Trigger(mode, forceRandom, count);
        }
    }
}
