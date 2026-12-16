using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedCoral : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Coral;
        public override int ValidTileType => ModContent.TileType<GrowbedCoral>();
        public override int GrowthSeconds => config.SecondsPerCoral;
        public override int MaxCapacity => config.MaxCapacityCoral;
    }
}