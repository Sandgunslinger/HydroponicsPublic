using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedDaybloom : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.Daybloom;
        public override int ValidTileType => ModContent.TileType<GrowbedDaybloom>();
        public override int GrowthSeconds => config.SecondsPerHerb;
        public override int MaxCapacity => config.MaxCapacityHerb;
    }
}