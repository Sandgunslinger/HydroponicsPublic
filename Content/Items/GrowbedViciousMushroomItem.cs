using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Hydroponics.Content.Tiles;

namespace Hydroponics.Content.Items
{

	public class GrowbedViciousMushroomItem : ModItem
	{
		public override void SetDefaults()
		{
            Item.DefaultToPlaceableTile(ModContent.TileType<GrowbedViciousMushroom>());
            Item.width = 36; // Width of an item sprite
            Item.height = 38; // Height of an item sprite
            Item.maxStack = 9999; // How many items can be in one inventory slot
            Item.value = Item.sellPrice(silver: 50); // Item sell price
            Item.rare = ItemRarityID.Green; // The color of item's name in game. Check https://terraria.wiki.gg/wiki/Rarity
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DirtBlock, 25)
                .AddIngredient(ItemID.CrimsonSeeds, 10)
                .AddIngredient(ItemID.ViciousMushroom, 5)
                .AddIngredient(ItemID.Glass, 20)
                .AddIngredient(ItemID.WaterBucket, 5)
                .AddIngredient(ItemID.CrimtaneOre, 6)
                .AddTile(TileID.TinkerersWorkbench) // crafting station
                .Register();
        }
    }
}