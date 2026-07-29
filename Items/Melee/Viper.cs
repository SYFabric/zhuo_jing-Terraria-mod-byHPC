using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.ID;

namespace 灼镜.Items.Melee/*名称:竹叶青
伤害:30
伤害类型:近战
攻速:3次/s
物品弹幕ai:吸血鬼刀弹幕ai
介绍:他好像是活的
合成表:毒刺*10 金或铂金锭*15 丛林孢子*10 木头*30
补充:
制作时期:肉前
*/
{
    class Viper : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("竹叶青");
            // // DisplayName.SetDefault("Viper");
            // Tooltip.SetDefault("它好像是活的");
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Item.damage = 24;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useStyle = 1;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.shoot = ModContent.ProjectileType<Projectiles.Venom1>();
            Item.crit = 15;
            Item.rare = 4;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            base.SetDefaults();

        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 plrToMouse = Main.MouseWorld - player.Center;
            float r = (float)Math.Atan2(plrToMouse.Y, plrToMouse.X);
            for (int i = -2; i <= 1; i++)
            {

                float r2 = r + i * MathHelper.Pi / 36f;
                Vector2 shootVel = r2.ToRotationVector2() * 10f;

                Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, shootVel, ModContent.ProjectileType<Projectiles.Venom>(), 30, 5, player.whoAmI);
            }
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        
        public override void AddRecipes()
        { 
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(331, 10);
        recipe.AddIngredient(209, 10);
        recipe.AddIngredient(9,20);
        recipe.AddTile(18);
        recipe.Register();
        }
        
    }
}



