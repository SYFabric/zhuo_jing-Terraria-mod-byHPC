using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
namespace 灼镜.Items.Magic
{
    class MoonLoveStory:ModItem
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.DamageType = DamageClass.Magic;
            Item.damage = 140;
            Item.crit = 55;
            Item.rare = 8;
            Item.noMelee = false;
            Item.useStyle = 5;
            Item.useTime = 15;
            Item.useAnimation = 30;
            Item.shoot = ModContent.ProjectileType<Projectiles.moon>();
            Item.shootSpeed = 5f;
            Item.height = 70;
            Item.width = 71;
            Item.autoReuse = true;
            Item.scale = 1f;
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Moon Love Story");
            // DisplayName.SetDefault("望舒情诗");
            // Tooltip.SetDefault("上面书写着一段不为人知的爱情故事");
        }
        public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-2, 0);
        }
        public override void AddRecipes()
        {
            base.AddRecipes();
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(3467, 10);
            recipe.AddIngredient(1266, 1);

            recipe.AddTile(18);
            recipe.Register();
        }

    }
}

