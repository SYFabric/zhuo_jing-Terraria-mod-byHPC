using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using 灼镜.Utils;

namespace 灼镜.Projectiles
{
    class Venom : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 30;
            Projectile.knockBack = 5;
            Projectile.friendly = true;
            Projectile.height = 28;
            Projectile.width = 9;
            Projectile.alpha = 0;
           
        }
        int n1 = 0;

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            for (int i = 0; i < 10; i++)
            {

                //Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
                // 生成dust
                Dust d = Dust.NewDustDirect(Projectile.position, 9, 28,
                    40, 1, 1, 10, Color.White, 1.2f);
                Dust.NewDustDirect(Projectile.position, 9, 28,
                    40, 1, 1, 10, Color.White, 1.2f);
                // 粒子效果无重力
                d.noGravity = true;
                // 粒子效果初速度乘以二
                d.velocity *= 1.5f;
                // Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
            }
        }
        public override void AI()
        {
            base.AI();
            for (int i = 0; i < 100; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.DarkGrass, 0f, 0f, 255, default(Color), 1f);
                dust.noGravity = true;
            }
           
            n1++;
            if (n1 < 50) {
                Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X)-1.57f;
            }
            if (n1 >= 50) {
                Projectile.alpha += 10;
                Projectile.rotation += 0.8f;
            }
            if (Projectile.alpha >= 255) {
                Projectile.Kill();
            }
        }

    }
}
