using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Security.Cryptography.X509Certificates;
using Terraria.ID;
using Terraria.Localization;
using 灼镜.Utils;
namespace 灼镜.Projectiles
{
    class SeaTyrant : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 44;
            Projectile.aiStyle = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 54;
            Projectile.height = 54;
            Projectile.friendly = true;
            Projectile.timeLeft = 300;
            Projectile.scale = 0.7f;
            Projectile.penetrate = 4;
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            for (int i = 0; i < 10; i++)
            {

                //Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
                // 生成dust
                Dust d = Dust.NewDustDirect(Projectile.position, 30, 30,
                    DustID.Water, 1, 1, 100, Color.White, 1.7f);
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
            Projectile.rotation += 0.3f;
            Projectile.alpha = 0;
            //粒子
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 33, 5f, 5f, 50, default(Color), 2f);
            dust.noGravity = true;

            

        }
    }
}
