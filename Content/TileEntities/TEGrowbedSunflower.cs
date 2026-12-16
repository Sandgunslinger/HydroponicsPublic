using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedSunflower : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Sunflower;
        public override int ValidTileType => ModContent.TileType<GrowbedSunflower>();
        public override int GrowthSeconds => config.SecondsPerSunflower;
        public override int MaxCapacity => config.MaxCapacitySunflower;
    }
}