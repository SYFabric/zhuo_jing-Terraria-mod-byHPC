using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.Localization;
using 灼镜.Utils;

namespace 灼镜.Projectiles
{
    class Light : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Light");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 32;
            Projectile.height = 11;
            Projectile.scale = 1.5f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.damage = 70;
            //projectile.penetrate = 10;
            //projectile.aiStyle = 1;
            Projectile.light = 2.0f;
            Projectile.aiStyle = -1;
            Projectile.rotation = 1;
            //aiType = -1;

            //aiType = ProjectileID.Shuriken;
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            for (int i = 0; i < 10; i++)
            {
                // 生成dust
                Dust d = Dust.NewDustDirect(Projectile.position, 20, 20,
                    MyDustId.RedLight, 1, 1, 100, Color.White, 1f);
                // 粒子效果无重力
                d.noGravity = true;
                // 粒子效果初速度乘以二
                d.velocity *= 1.5f;
                // Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
            }

        }
        public override void AI()
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, 20, 20, 57, 0f, 0f, 5, default, 2f);
            dust.noGravity = true;
            // 让粒子默认的运动速度归零
            dust.velocity *= 0;
            // 让粒子始终处于弹幕的中心位置
            //dust.position = projectile.Center;
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);
            /*{
                // 火焰粒子特效
                Dust dust = Dust.NewDustDirect(projectile.position, 20, 20, 56, 0f, 0f, 5, default, 1f);
                // 粒子特效不受重力
                dust.noGravity = true;
                dust.position = projectile.Center;
                //projectile.position -= new Vector2(10f, 5.0f);
                //projectile.rotation += 10f;
                // 累加计时器

            }*/
        }
    }
}
            /*public override void AI()
            {
                // 火焰粒子特效
                Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height,41, 0f, 0f, 100, default(Color), 3f);
                // 粒子特效不受重力
                dust.noGravity = true;
            }*/

        




    
    

