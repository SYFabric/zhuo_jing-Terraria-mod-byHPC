using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
/*工作提示:迅速投出莲花瓣，攻击到敌人后炸开成更多的莲花瓣（爆开一段距离）并追踪到刚才（旋转式）攻击到的敌人。有几率在玩家（使用者）周围生成荷盾（20%生成，敌人触碰到荷盾击退受伤荷盾消失，盾可叠加） 
 * 当背包里有其他投掷武器，一起被投出去（速度啥的都是荷莲扇的数值） 拖尾滞留弹幕，玩家（同队伍）碰到恢复10生命 当附近玩家（包括自己）生命高于70%时消耗10生命提高20伤害，当生命低于50时莲花盾的生成几率变为30% boss战时伤害提升到320
获取:待定*/
/*伤害300
击退3
速度15
射出速度20
暴击率10%*/
namespace 灼镜.Items.Thrown
{
    class LotusFan:ModItem
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 150;
            Item.knockBack = 3;
            Item.crit = 6;
            Item.useTime=15;
            Item.useAnimation=15;
            Item.useStyle = 5;
            Item.DamageType = DamageClass.Throwing;
            Item.shoot = ModContent.ProjectileType<Projectiles.grass.grass1>();
            Item.shootSpeed = 10f;
            Item.rare = 10;
            Item.autoReuse = true;
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("荷莲扇");
            Tooltip.SetDefault("她被迫沉默了太久，这到底是谁的错\n"+ 
                "迅速投出莲花瓣，攻击到敌人后炸开成更多的莲花瓣\n" +
                "有几率在玩家（使用者）周围生成荷盾（20%生成，敌人触碰到荷盾击退受伤荷盾消失，盾可叠加）\n" + 
                "拖尾滞留弹幕，玩家（同队伍）碰到恢复10生命\n" + 
                "当生命低于50时莲花盾的生成几率变为30%\n");
        }
        public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {
           
            
            
            
            return base.UseItem(player);

        }
        public override bool CanUseItem(Player player)
        {
            if (Main.rand.Next(6) == 0&& player.statLife >= player.statLifeMax * 0.3)
            {
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center + new Vector2(10f,0f), new Vector2(5f, 0f).RotatedBy(-0.2f), ModContent.ProjectileType<Projectiles.grass.grass3>(),100, 20, player.whoAmI); ;
            }
            else if (Main.rand.Next(4)==0&&player.statLife<=player.statLifeMax*0.3) {
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center + new Vector2(10f, 0f), new Vector2(5f, 0f).RotatedBy(-0.2f), ModContent.ProjectileType<Projectiles.grass.grass3>(), 100, 20, player.whoAmI); ;


            }
            return base.CanUseItem(player);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 plrToMouse = Main.MouseWorld - player.Center;
            float r = (float)Math.Atan2(plrToMouse.Y, plrToMouse.X);
            for (int i = -2; i <= 2; i++)
            {

                float r2 = r + i * MathHelper.Pi / 36f;
                Vector2 shootVel = r2.ToRotationVector2() * 10f;
               
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, shootVel, ModContent.ProjectileType<Projectiles.grass.grass1>(), 200, 5, player.whoAmI);
            }
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

    }
}


