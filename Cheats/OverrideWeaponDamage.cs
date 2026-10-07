using CTDynamicModMenu.Commands;
using HarmonyLib;


namespace FSCheat.Cheats
{
    internal class OverrideWeaponDamage : CustomCommand
    {
        public override string Name => "Override Weapon DMG";

        public override string Description => "Overrides the base damage of all weapons (set the value with the Damage slider)";

        public override string Format => "/overridedamage";
        public override string Category => "Weapons";
        public override bool IsToggle => true;
        private static bool overrideOn = false;
        public override bool IsEnabled
        {
            get => overrideOn;
            set => overrideOn = value;
        }
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;
        private static CommandSlider damageSlider;
        private static int Damage => damageSlider?.IntValue ?? 1000;

        public OverrideWeaponDamage()
        {
            damageSlider = AddIntSlider("Damage", 1, 1000, 1000, "Base damage every weapon deals while the override is enabled");
        }

        public override void Execute(CommandInput message)
        {
            Utils.DisplayMessage("Weapon Damage Override: " + (overrideOn ? "Enabled" : "Disabled") + $" (damage {Damage})");
        }

        // Only the values the game reads are overridden. The shared DwellerWeaponItem definitions must stay
        // untouched: crafting looks up recipes, junk, cost and time by the weapon's AverageDamage, so
        // changing m_DamageMin/m_DamageMax broke weapon crafting.

        // Room combat (incidents, raiders, etc.) and quest fights
        [HarmonyPatch(typeof(DwellerWeaponItem), "get_RandomDamage")]
        [HarmonyPostfix]
        private static void RandomDamagePostfix(ref float __result)
        {
            if (overrideOn)
                __result = Damage;
        }

        // Wasteland exploration and the dweller stats display; keeps damage bonuses (pets etc.) on top
        [HarmonyPatch(typeof(DwellerStats), "get_DamageMin")]
        [HarmonyPostfix]
        private static void DwellerStatsDamageMinPostfix(ref int __result, int ___m_damageMin)
        {
            if (overrideOn)
                __result += Damage - ___m_damageMin;
        }

        [HarmonyPatch(typeof(DwellerStats), "get_DamageMax")]
        [HarmonyPostfix]
        private static void DwellerStatsDamageMaxPostfix(ref int __result, int ___m_damageMax)
        {
            if (overrideOn)
                __result += Damage - ___m_damageMax;
        }

        [HarmonyPatch(typeof(DwellerWeaponItem), "GetDamageAsString")]
        [HarmonyPostfix]
        private static void GetDamageAsStringPostfix(ref string __result)
        {
            if (overrideOn)
                __result = Damage.ToString();
        }

        [HarmonyPatch(typeof(DwellerWeaponItem), "GetName")]
        [HarmonyPostfix]
        private static void GetNamePostfix(ref string __result)
        {
            if (overrideOn)
                __result = "OP " + __result;
        }
    }
}
