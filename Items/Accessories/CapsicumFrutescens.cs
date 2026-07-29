using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace 灼镜.Items.Accessories
{
    class CapsicumFrutescens : ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("CapsicumFrutescens");
            // DisplayName.SetDefault("小米辣");
            // // Tooltip.SetDefault("I love China!");
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？
            Tooltip.SetDefault("增加3%所有伤害\n"+"“我爱中国”");
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            base.UpdateAccessory(player, hideVisual);
            player.GetDamage(DamageClass.Melee) += 0.03F;
            player.GetDamage(DamageClass.Magic) += 0.03F;
            player.GetDamage(DamageClass.Summon) += 0.03f;
            player.GetDamage(DamageClass.Ranged) += 0.03f;
            player.lifeRegenTime += 10;
            bool hassword = false;
        }





        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.width = 22;
            Item.height = 22;
            Item.defense = 15;
            Item.rare = 8;
            Item.value = Item.sellPrice(0, 10, 0, 0);
        }
        public class CapGlobalnpc : GlobalNPC
        {
            public override void OnKill(NPC npc)
            {
                base.OnKill(npc);
                if (npc.type == 3)
                {
                    if (Main.rand.Next(100) == 0)
                    {
                        Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, Mod.Find<ModItem>("CapsicumFrutescens").Type, 1);
                    }
                }
            }
        }




    }
}




