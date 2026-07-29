using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

using Terraria.ID;

namespace 灼镜.Items.Accessories
{
    
    class Meteoriteplayer : ModPlayer
    {

        
    }
    class MeteoriteDebris:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Meteorite Debris");
            // DisplayName.SetDefault("陨石碎片");
            Tooltip.SetDefault("在陨石矿的反应下出现的，闪烁着奇怪的光\n"+"增加无敌时间，增加所有伤害3%，增加所有暴击5%");
        }
        
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            
            Item.width = 17;
            Item.height = 24;
            Item.rare = 5;
            Item.defense += 2;
            
        }
        int n1 = 20;
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.GetCritChance(DamageClass.Magic) += 5;
            player.GetCritChance(DamageClass.Melee) += 5;
            player.GetCritChance(DamageClass.Ranged) += 5;
            player.GetCritChance(DamageClass.Throwing) += 5;
            //增加玩家无敌时间
            if (n1==20) {
                n1 = 21;
                player.immuneTime += 10;
                return;
            }
            base.UpdateAccessory(player, hideVisual);  
        }


        /*public class Globalnpc : GlobalNPC
        {
            
            public override void NPCLoot(NPC npc)
             {
                base.NPCLoot(npc);
                if (npc.type ==NPCID.MeteorHead)
                 {
                     if (Main.rand.Next(0) == 1)
                     {
                         Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, mod.ItemType("Meteorite"), 1);
                     }
                 }
                
            }
         }*/
        public override void AddRecipes()
        {
            base.AddRecipes();
            Recipe recipe = CreateRecipe();
            
            recipe.AddIngredient(117, 25);
            recipe.AddIngredient(150, 10);
            recipe.AddIngredient(154, 10);
            recipe.AddTile(77);
            recipe.Register();
        }




    }
}


