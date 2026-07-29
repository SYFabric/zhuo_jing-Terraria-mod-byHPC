using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
namespace 灼镜.Items.Melee
{
    class SoybeanFirsbee : ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("SoybeanFirsbee");
            // DisplayName.SetDefault("流汗黄豆");
            // // Tooltip.SetDefault("you jb who");
            // Tooltip.SetDefault("你寄吧谁啊");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.scale = 0.001f;
            Item.damage = 54;
            Item.knockBack = 4f;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.rare = 3;
            Item.width = 21;
            Item.height = 21;
            Item.crit = 42;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.useStyle = 1;
            Item.shoot = ModContent.ProjectileType<Projectiles.SoybeanFirsbee>();
            Item.shootSpeed = 15;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(520, 20);
            recipe.AddIngredient(521, 20);
            recipe.AddTile(134);
            recipe.Register();
        }
    }
}

