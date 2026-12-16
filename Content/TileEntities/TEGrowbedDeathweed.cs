using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedDeathweed : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Deathweed;
        public override int ValidTileType => ModContent.TileType<GrowbedDeathweed>();
        public override int GrowthSeconds => config.SecondsPerHerb;
        public override int MaxCapacity => config.MaxCapacityHerb;
    }
}