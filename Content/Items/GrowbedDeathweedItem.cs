using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Hydroponics.Content.Tiles;

namespace Hydroponics.Content.Items
{
    public class PlanterRecipeGroup : ModSystem
    {
        public static RecipeGroup DeathweedPlanterBoxes;

        public override void Unload()
        {
            DeathweedPlanterBoxes = null;
        }

        public override void AddRecipeGroups()
        {
            // LegacyMisc.37 is the localized text for "Any"
            DeathweedPlanterBoxes = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} Deathweed Planter Box",
                ItemID.CrimsonPlanterBox,
                ItemID.CorruptPlanterBox
            );

            RecipeGroup.RegisterGroup("Hydroponics:DeathweedPlanterBox", DeathweedPlanterBoxes);
        }
    }
    public class GrowbedDeathweedItem : ModItem
	{
		public override void SetDefaults()
		{
            Item.DefaultToPlaceableTile(ModContent.TileType<GrowbedDeathweed>());
            Item.width = 36; // Width of an item sprite
            Item.height = 38; // Height of an item sprite
            Item.maxStack = 9999; // How many items can be in one inventory slot
            Item.value = Item.sellPrice(silver: 50); // Item sell price
            Item.rare = ItemRarityID.Green; // The color of item's name in game. Check https://terraria.wiki.gg/wiki/Rarity
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(PlanterRecipeGroup.DeathweedPlanterBoxes, 25)
                .AddIngredient(ItemID.DeathweedSeeds, 25)
                .AddIngredient(ItemID.Glass, 20)
                .AddIngredient(ItemID.WaterBucket, 5)
                .AddIngredient(ItemID.Amethyst, 6)
                .AddTile(TileID.TinkerersWorkbench) // crafting station
                .Register();
        }
    }
}