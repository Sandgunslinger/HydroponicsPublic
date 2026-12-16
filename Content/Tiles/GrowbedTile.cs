using Microsoft.Xna.Framework;
using Hydroponics.Content.TileEntities;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

public abstract class GrowbedTile<T> : ModTile where T : TEGrowbed
{
    protected virtual void SetSize()
    {
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
        TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
    }
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true; // Required for multi-tiles
        Main.tileNoAttach[Type] = true;       // Other tiles can't attach to it
        Main.tileLavaDeath[Type] = false;      // Not destroyed by lava
        TileID.Sets.HasOutlines[Type] = true;  // Used for outlines when smart-cursoring
        TileID.Sets.DisableSmartCursor[Type] = true;

        SetSize();
        TileObjectData.newTile.HookPostPlaceMyPlayer =
            ModContent.GetInstance<T>().Generic_HookPostPlaceMyPlayer;
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(150, 150, 150), CreateMapEntryName());
        DustType = DustID.Stone;
    }

    public override bool RightClick(int i, int j)
    {
        if (!TileEntity.TryGet(i, j, out T te))
            return false;

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write(te.ID);
            packet.Send();
        }
        else
            te.DropItems(Main.LocalPlayer);

        return true;
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        if (TileEntity.ByPosition.TryGetValue(new Point16(i, j), out TileEntity entity)
            && entity is T te)
            te.DropItems(Main.LocalPlayer);

        ModContent.GetInstance<T>().Kill(i, j);
    }

    public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
}