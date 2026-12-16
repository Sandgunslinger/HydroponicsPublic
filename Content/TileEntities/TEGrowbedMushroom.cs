using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedMushroom : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Mushroom;
        public override int ValidTileType => ModContent.TileType<GrowbedMushroom>();
        public override int GrowthSeconds => config.SecondsPerMushroom;
        public override int MaxCapacity => config.MaxCapacityMushroom;
    }
}