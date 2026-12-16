using Hydroponics.Content.Configs;
using Hydroponics.Content.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Hydroponics.Content.TileEntities
{
    public class TEGrowbedViciousMushroom : TEGrowbed
    {
        GrowbedConfig config = ModContent.GetInstance<GrowbedConfig>();
        public override int ItemType => ItemID.ViciousMushroom;
        public override int ValidTileType => ModContent.TileType<GrowbedViciousMushroom>();
        public override int GrowthSeconds => config.SecondsPerViMushroom;
        public override int MaxCapacity => config.MaxCapacityViMushroom;
    }
}