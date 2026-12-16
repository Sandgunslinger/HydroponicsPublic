using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Hydroponics.Content.TileEntities;

namespace Hydroponics
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class Hydroponics : Mod
	{
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            int id = reader.ReadInt32();

            if (Main.netMode == NetmodeID.Server
                && TileEntity.ByID.TryGetValue(id, out TileEntity entity)
                && entity is IHarvestable growbed)
            {
                growbed.DropItems(Main.player[whoAmI]);
            }
        }
    }
}
