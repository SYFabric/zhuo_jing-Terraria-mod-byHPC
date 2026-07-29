using Terraria.DataStructures;
using Terraria.ID;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace 灼镜.Items.Ranged
{
    class ImmortalStar: ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("ImmortalStar");
            // DisplayName.SetDefault("不陨天杵");
            Tooltip.SetDefault("我一直知道，天空中划过的落星，\n" +   "总有一颗是属于那个战士的!");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 75;
            Item.crit = 51;
            Item.knockBack = 3;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 10;
            Item.useStyle = 5;
            Item.useAnimation = 20;
            Item.noMelee = false;
            Item.useAmmo = 75;
            Item.shoot = ModContent.ProjectileType<Projectiles.Star>();
            Item.shootSpeed = 18f;
            Item.autoReuse = true;
            Item.rare = 5;
           
        Item.UseSound = SoundID.Item9;

        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Item.useTime <= 1)
            {

                for (float r = 0f; r < MathHelper.TwoPi; r += MathHelper.TwoPi / 16f)
                {

                    Vector2 vel = new Vector2((float)Math.Cos(r), (float)Math.Sin(r)) * 10f;
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, vel, type, 100, 10f, player.whoAmI);


                }
                Item.useTime = 10;
                Item.useAnimation = 20;
            }

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        public override bool CanUseItem(Player player)
        {
            Item.useTime += -1;
            Item.useAnimation -= 2;

            if (Item.useTime <= 1)
            {
                Item.shoot = ModContent.ProjectileType<Projectiles.kulou>();
                Item.shootSpeed = 5f;
                
                

            }
            else { 
            Item.shoot = ModContent.ProjectileType<Projectiles.Star>();
            Item.shootSpeed = 18f;
            }
            int n1 = 1;

            return base.CanUseItem(player);
        }
        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            
            return Main.rand.Next(10) < 3;
        }
        public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-20, 0);
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(75, 300);
            recipe.AddIngredient(94, 50);
            recipe.AddIngredient(154, 30);
            recipe.AddIngredient(197, 1);
            recipe.AddIngredient(3467, 10);
            recipe.AddTile(412);
            recipe.Register();
            base.AddRecipes();

        }

    }
    }





