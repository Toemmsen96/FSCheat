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

        public override string Description => "Check the incident types that should never happen on their own (random incidents, deathclaws drawn by the radio or an open door). The other types still happen. Failed rushes are not affected (see No Rush Fail), and the Events commands still work";

        // No arguments in the format, so the menu shows the checkboxes instead of asking for text.
        // Typed arguments still work: /blockincident <type|all|none|list>
        public override string Format => "/blockincident";
        public override bool ExpandOnClick => true;
        public override string Category => EventManager.Category;
        public override bool IsToggle => false;
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        // One checkbox per incident type, checked = blocked. The menu library saves and loads them.
        private static readonly Dictionary<ERoomEmergencyMode, CommandCheckbox> checkboxes = new Dictionary<ERoomEmergencyMode, CommandCheckbox>();

        public BlockIncidents()
        {
            foreach (ERoomEmergencyMode mode in EventManager.TriggerableTypes)
            {
                string name = EventManager.DisplayName(mode);
                checkboxes[mode] = AddCheckbox(name, false, $"Block {name.ToLowerInvariant()} from happening on their own");
            }
        }

        private static bool IsBlocked(ERoomEmergencyMode mode)
        {
            return checkboxes.TryGetValue(mode, out CommandCheckbox checkbox) && checkbox.Value;
        }

        private static void SetAll(bool blocked)
        {
            foreach (CommandCheckbox checkbox in checkboxes.Values) checkbox.Value = blocked;
        }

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
                SetAll(true);
            }
            else if (key == "none" || key == "clear")
            {
                SetAll(false);
            }
            else if (EventManager.TryParseType(arg, out ERoomEmergencyMode mode))
            {
                CommandCheckbox checkbox = checkboxes[mode];
                checkbox.Value = !checkbox.Value;
                Utils.DisplayMessage(EventManager.DisplayName(mode) + (checkbox.Value ? " blocked." : " can happen again."));
            }
            else
            {
                Utils.DisplayError($"Unknown incident type '{arg}'. Types: " + EventManager.TypeList);
                return;
            }

            SaveConfig();
            string[] blocked = checkboxes.Values.Where(c => c.Value).Select(c => c.Name).ToArray();
            Utils.DisplayMessage("Blocked incidents: " + (blocked.Length == 0 ? "none" : string.Join(", ", blocked)));
        }

        // Up to 1.5.6 the blocked types were saved as one comma separated list. Move it to the checkboxes once.
        private const string LegacyConfigKey = "Block Incident Type: Blocked";

        public override void LoadCustomConfig()
        {
            var legacy = CTDynamicModMenu.CTDynamicModMenu.Instance.Config.Bind<string>("Command Settings", LegacyConfigKey, "", "No longer used, replaced by one setting per incident type");
            if (string.IsNullOrEmpty(legacy.Value)) return;

            string[] saved = legacy.Value.Split(',').Select(part => part.Trim()).ToArray();
            foreach (KeyValuePair<ERoomEmergencyMode, CommandCheckbox> entry in checkboxes)
            {
                if (saved.Contains(entry.Key.ToString())) entry.Value.Value = true;
            }
            legacy.Value = "";
            SaveConfig();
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
            if (IsBlocked(emergency)) __result = false;
        }
    }
}
