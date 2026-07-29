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
    class Paperdart : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Paperdart");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 19;
            Projectile.height = 19;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.timeLeft = 1800;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.damage = 13;
            Projectile.penetrate = 4;
            Projectile.aiStyle = 1;

            //aiType = ProjectileID.Shuriken;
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
        /*public override void AI()
        {
            // 火焰粒子特效
            Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height,41, 0f, 0f, 100, default(Color), 3f);
            // 粒子特效不受重力
            dust.noGravity = true;
        }*/

    }
}



    
    

