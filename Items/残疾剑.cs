using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace 灼镜.Items
{
    class 残疾剑:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("生锈的剑");
            Tooltip.SetDefault("光泽褪去\n" +
                "曾经的剑渐渐露出的真面目\n" +
                "使用以召唤七分剑体\n" +
                "请勿在七分剑体存活的情况下使用，否则会减少物品数量但是不会召唤第二个七分剑体");
        }
        public override void SetDefaults()
        {
            Item.useStyle = 4;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.maxStack = 20;
            Item.consumable = true;
            Item.useTurn = true;
            base.SetDefaults();
        }
        bool b1 = true;
        NPC target = null;
        public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {
            foreach (var npc in Main.npc) {
                if (npc.type == ModContent.NPCType<NPCs.七分剑体>())
                {
                    target = npc;
                    if (!npc.active) {
                        target = null;
                    
                    }

                }
              

            }
            if (target==null) {
                NPC.NewNPC(player.GetSource_ItemUse(Item), (int)player.position.X + 200, (int)player.position.Y - 200, ModContent.NPCType<NPCs.七分剑体>());
                Main.NewText("你们惊动了七分剑体", Color.Red);
                SoundEngine.PlaySound(SoundID.Roar, player.position);

            }
          
            return true;
        }
    }
}


