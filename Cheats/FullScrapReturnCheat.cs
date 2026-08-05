using System.Collections.Generic;
using CTDynamicModMenu.Commands;
using HarmonyLib;

namespace FSCheat.Cheats
{
    internal class FullScrapReturnCheat : CustomCommand
    {
        public override string Name => "Full Scrap Return";

        public override string Description => "Toggle to get back the full crafting recipe (all junk components) when scrapping an item, instead of a random partial amount";

        public override string Format => "/fullscrapreturn";
        public override string Category => "Items";
        public override bool IsToggle => true;
        private static bool isEnabled = false;
        public override bool IsEnabled { get => isEnabled; set => isEnabled = value; }
        public override bool HasConfig { get; } = true;
        public override bool PersistConfig { get; } = true;

        public override void Execute(CommandInput message)
        {
            Utils.DisplayMessage("Full Scrap Return: " + (isEnabled ? "Enabled" : "Disabled"));
        }

        [HarmonyPatch(typeof(ScrappingParameters), "ScrapItems")]
        [HarmonyPostfix]
        private static void ScrapItemsPostfix(ref List<KeyValuePair<DwellerJunkItem, int>> __result, DwellerItem item, int amountScrapped)
        {
            if (!isEnabled) return;

            RecipeList.Recipe recipe = MonoSingleton<GameParameters>.Instance.Items.CraftParameters.GetScrappingRecipeForItem(item);
            if (recipe == null) return;

            Dictionary<string, int> totals = new Dictionary<string, int>();
            foreach (RecipeList.IngredientEntry ingredient in recipe.Ingredients)
            {
                string junkId = ingredient.GetIngredient().JunkId;
                int count = ingredient.Count * amountScrapped;
                if (totals.ContainsKey(junkId))
                {
                    totals[junkId] += count;
                }
                else
                {
                    totals[junkId] = count;
                }
            }

            List<KeyValuePair<DwellerJunkItem, int>> result = new List<KeyValuePair<DwellerJunkItem, int>>();
            foreach (KeyValuePair<string, int> total in totals)
            {
                DwellerJunkItem junk = MonoSingleton<GameParameters>.Instance.Items.GetJunk(total.Key);
                result.Add(new KeyValuePair<DwellerJunkItem, int>(junk, total.Value));
            }
            __result = result;
        }
    }
}
