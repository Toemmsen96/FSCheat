using System;
using System.Collections.Generic;
using System.Linq;
using CTDynamicModMenu.Commands;
using HarmonyLib;

namespace FSCheat.Cheats
{
    internal class BlockIncidents : CustomCommand
    {
        public override string Name => "Block Incident Type";

        public override string Description => "Toggle whether an incident type can happen on its own (random incidents, deathclaws drawn by the radio or an open door). Blocked types are left out of the random pick, so the other types still happen. Use 'list' to show, 'all' / 'none' to block or allow everything. Failed rushes are not affected (see /norushfail), and the Events commands still work";

        public override string Format => "/blockincident <type|all|none|list>";
        public override string Category => EventManager.Category;
        public override bool IsToggle => false;
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        private static readonly HashSet<ERoomEmergencyMode> blocked = new HashSet<ERoomEmergencyMode>();

        // Set while we ask the game whether a type is allowed for our own trigger, so the user's
        // block list does not stop an explicit /incident, /raiders, ... command.
        [ThreadStatic] private static bool bypass;

        internal static bool IsAllowedIgnoringUserBlocks(ERoomEmergencyMode mode)
        {
            bypass = true;
            try { return VaultEmergencyState.IsAllowed(mode); }
            finally { bypass = false; }
        }

        public override void Execute(CommandInput message)
        {
            string arg = message != null && message.Args.Count > 0 ? message.Args[0] : "list";
            string key = arg.ToLowerInvariant();

            if (key == "list")
            {
                // nothing to change, just report below
            }
            else if (key == "all")
            {
                foreach (ERoomEmergencyMode mode in EventManager.TriggerableTypes) blocked.Add(mode);
            }
            else if (key == "none" || key == "clear")
            {
                blocked.Clear();
            }
            else if (EventManager.TryParseType(arg, out ERoomEmergencyMode mode))
            {
                if (blocked.Remove(mode))
                {
                    Utils.DisplayMessage($"{EventManager.DisplayName(mode)} can happen again.");
                }
                else
                {
                    blocked.Add(mode);
                    Utils.DisplayMessage($"{EventManager.DisplayName(mode)} blocked.");
                }
            }
            else
            {
                Utils.DisplayError($"Unknown incident type '{arg}'. Types: " + EventManager.TypeList);
                return;
            }

            SaveConfig();
            Utils.DisplayMessage("Blocked incidents: " + (blocked.Count == 0 ? "none" : string.Join(", ", blocked.Select(EventManager.DisplayName).ToArray())));
        }

        private const string ConfigKey = "Block Incident Type: Blocked";

        public override void LoadCustomConfig()
        {
            string saved = CTDynamicModMenu.CTDynamicModMenu.Instance.Config.Bind<string>("Command Settings", ConfigKey, "", "Comma separated incident types that can't happen on their own").Value;
            blocked.Clear();
            if (string.IsNullOrEmpty(saved)) return;
            foreach (string part in saved.Split(','))
            {
                if (Enum.IsDefined(typeof(ERoomEmergencyMode), part.Trim())
                    && Array.IndexOf(EventManager.TriggerableTypes, (ERoomEmergencyMode)Enum.Parse(typeof(ERoomEmergencyMode), part.Trim())) >= 0)
                {
                    blocked.Add((ERoomEmergencyMode)Enum.Parse(typeof(ERoomEmergencyMode), part.Trim()));
                }
            }
        }

        public override void SaveCustomConfig()
        {
            CTDynamicModMenu.CTDynamicModMenu.Instance.Config.Bind<string>("Command Settings", ConfigKey, "", "Comma separated incident types that can't happen on their own").Value
                = string.Join(",", blocked.Select(m => m.ToString()).ToArray());
        }

        // VaultEmergencyState.IsAllowed is the game's own gate for incident types (used for season
        // blocklists). The random incident roll (CheckRandomEmergency) skips types that are not
        // allowed, so the remaining types share the chance; DoDeathclawEmergency (radio / open door)
        // refuses blocked deathclaws before starting its cooldown.
        [HarmonyPatch(typeof(VaultEmergencyState), nameof(VaultEmergencyState.IsAllowed))]
        [HarmonyPostfix]
        private static void IsAllowedPostfix(ERoomEmergencyMode emergency, ref bool __result)
        {
            if (bypass || !__result) return;
            if (blocked.Contains(emergency)) __result = false;
        }
    }
}
