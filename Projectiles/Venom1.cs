using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
    class Venom1:ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.damage = 0;
            Projectile.friendly = true;
            Projectile.height = 1;
            Projectile.width = 1;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 10;
            base.SetDefaults();
        }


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
    }
}
