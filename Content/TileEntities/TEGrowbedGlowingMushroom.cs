using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedGlowingMushroom : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.GlowingMushroom;
        public override int ValidTileType => ModContent.TileType<GrowbedGlowingMushroom>();
        public override int GrowthSeconds => config.SecondsPerGlowingMushroom;
        public override int MaxCapacity => config.MaxCapacityGlowingMushroom;
        public override int ProductionAmount => config.blockProduction;
    }
}