using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace 灼镜.Items.Ranged
{
    class Storm:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Storm");
            // DisplayName.SetDefault("暴风骤雨");
            // Tooltip.SetDefault("腾天倒地，驱雷奔云");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DamageType = DamageClass.Ranged;
            Item.damage = 50;
            Item.crit = 10;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.noMelee = true;
            Item.useStyle = 5;
            Item.autoReuse=true;
            Item.shoot = ModContent.ProjectileType<Projectiles.Storm>();
            Item.shootSpeed = 20f;
            Item.rare = 8;
            Item.UseSound = SoundID.Item9;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-15, 0);
        }
        public override void AddRecipes()
        {
            base.AddRecipes();

            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(520, 5);
            recipe.AddIngredient(521, 5);
            recipe.AddIngredient(75, 10);
            recipe.AddIngredient(197, 1);
            recipe.AddIngredient(1244, 1);
            recipe.AddTile(134);
            recipe.Register();
        }

    }
}

