using System;
using System.IO;
using Hydroponics.Content.TileEntities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

public abstract class TEGrowbed : ModTileEntity, IHarvestable
{
    public abstract int ItemType { get; }
    public abstract int ValidTileType { get; }
    public abstract int GrowthSeconds { get; }
    public abstract int MaxCapacity { get; }
    public virtual int ProductionAmount => 1;
    private int timer;
    public int Stack { get; private set; }

    public override bool IsTileValidForEntity(int x, int y)
    {
        Tile tile = Main.tile[x, y];
        return tile.HasTile
            && tile.TileType == ValidTileType
            && tile.TileFrameX == 0
            && tile.TileFrameY == 0;
    }

    // Only runs in singleplayer and on the server
    public override void Update()
    {

        if (++timer < GrowthSeconds * 60)
            return;

        timer = 0;
        Produce();
    }

    protected virtual void Produce()
    {
        if (Stack < MaxCapacity)
        {
            Stack = Math.Min(Stack + ProductionAmount, MaxCapacity);
            Sync();
        }
    }

    public virtual void DropItems(Player player)
    {
        // Multiplayer clients must not spawn or remove the items themselves
        if (Main.netMode == NetmodeID.MultiplayerClient || Stack <= 0)
            return;

        TileObjectData tile = TileObjectData.GetTileData(ValidTileType, 0);

        Item.NewItem(new EntitySource_TileInteraction(player, Position.X, Position.Y),
            Position.X * 16, (Position.Y + tile.Height - 2) * 16, 48, 32,
            ItemType, Stack);

        Stack = 0;
        Sync();
    }

    private void Sync()
    {
        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendData(MessageID.TileEntitySharing, number: ID, number2: Position.X, number3: Position.Y);
    }

    public override void SaveData(TagCompound tag)
    {
        tag["timer"] = timer;
        tag["stack"] = Stack;
    }

    public override void LoadData(TagCompound tag)
    {
        timer = tag.GetInt("timer");
        Stack = tag.GetInt("stack");
    }

    public override void NetSend(BinaryWriter writer)
    {
        writer.Write(timer);
        writer.Write(Stack);
    }

    public override void NetReceive(BinaryReader reader)
    {
        timer = reader.ReadInt32();
        Stack = reader.ReadInt32();
    }
}