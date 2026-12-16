using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedPumpkin : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Pumpkin;
        public override int ValidTileType => ModContent.TileType<GrowbedPumpkin>();
        public override int GrowthSeconds => config.SecondsPerPumpkin;
        public override int MaxCapacity => config.MaxCapacityPumpkin;
        public override int ProductionAmount => config.blockProduction;
    }
}