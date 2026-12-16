using Terraria.DataStructures;
using Terraria.ObjectData;

namespace Hydroponics.Content.Tiles
{
    public abstract class GrowbedTileTall<T> : GrowbedTile<T> where T : TEGrowbed
    {
        protected override void SetSize()
        {
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.Origin = new Point16(1, 3);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 18 };
        }
    }
}