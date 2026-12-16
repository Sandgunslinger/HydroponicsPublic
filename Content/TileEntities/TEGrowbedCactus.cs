using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedCactus : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Cactus;
        public override int ValidTileType => ModContent.TileType<GrowbedCactus>();
        public override int GrowthSeconds => config.SecondsPerCactus;
        public override int MaxCapacity => config.MaxCapacityCactus;
        public override int ProductionAmount => config.blockProduction;
    }
}