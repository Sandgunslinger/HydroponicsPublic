using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedVileMushroom : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.VileMushroom;
        public override int ValidTileType => ModContent.TileType<GrowbedVileMushroom>();
        public override int GrowthSeconds => config.SecondsPerViMushroom;
        public override int MaxCapacity => config.MaxCapacityViMushroom;
    }
}