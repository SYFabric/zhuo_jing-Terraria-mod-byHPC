using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;
using 灼镜.Utils;
using Microsoft.Xna.Framework;

namespace 灼镜.Projectiles
{
    
    class CardP:ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 15;
            Projectile.height = 22;
            Projectile.scale = 1.5F;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.aiStyle = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.damage = 21;
            Projectile.penetrate = 3;
            
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            for (int i = 0; i < 10; i++)
            {

                Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                // 生成dust
                Dust d = Dust.NewDustDirect(Projectile.position, 20, 20,
                    MyDustId.Smoke, 1, 1, 100, Color.White, 1f);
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
            /*if (projectile.timeLeft < 599) {
                Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height);
            }*/
            if (Projectile.timeLeft < 597)
            {
                // 火焰粒子特效
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height
                    , MyDustId.BlueWhiteBubble, 5f, 5f, 50, default(Color), 1.5f);
                // 粒子特效不受重力
                dust.noGravity = true;
            }
        }

    }
   
}
