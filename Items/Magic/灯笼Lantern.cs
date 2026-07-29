using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
namespace 灼镜.Items.Magic
{
    class 灯笼Lantern : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("灯笼");
            // // DisplayName.SetDefault("Lantern");
            // Tooltip.SetDefault("传统灯笼，似乎");
            //Item.staff[item.type] = true;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 13;
            Item.knockBack = 2;
            Item.crit = 8;
            Item.rare = 3;
            Item.useStyle = 5;
            Item.useTime = 30;
            Item.useAnimation = 15;
            Item.mana = 5;
            // Item.staff[item.type] = true;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ModContent.ProjectileType<Projectiles.火焰Frie>();
            Item.shootSpeed = 8f;
            Item.scale = 0.0001f;
        }
     
        public override Vector2? HoldoutOffset()
        {
           
            return new Vector2(0, 21);
        }
        /* public override bool HoldItemFrame(Player player)
         {
             // 选中武器的时候设置为第3帧
             player.bodyFrame.Y = player.bodyFrame.Height * 3;
             return true;
         }*/
        public override void AddRecipes()
        {
            base.AddRecipes();
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(9, 30);
            recipe1.AddIngredient(22, 10);
            recipe1.AddIngredient(225, 10);
            recipe1.AddIngredient(85, 12);
            recipe1.AddTile(18);
            recipe1.Register();
            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(9, 30);
            recipe2.AddIngredient(704, 10);
            recipe2.AddIngredient(225, 10);
            recipe2.AddIngredient(85, 12);
            recipe2.AddTile(18);
            recipe2.Register();

        }



    }
}
