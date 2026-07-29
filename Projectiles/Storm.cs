using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using System.Security.Cryptography.X509Certificates;
using Terraria.ID;
using Terraria.Localization;
using 灼镜.Utils;
namespace 灼镜.Projectiles
{
    class Storm : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 0;
            Projectile.width = 20;
            Projectile.height=20;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.timeLeft = 240;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center + new Vector2(0, -100), new Vector2(0, 0), ModContent.ProjectileType<Storm1>(), 0, 0, Projectile.owner);
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            for (int i = 0; i < 10; i++)
            {

                //Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
                // 生成dust
                Dust d = Dust.NewDustDirect(Projectile.position, 30, 30,
                    42, 1, 1, 100, Color.White, 1.7f);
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
            if (Projectile.timeLeft < 300) ;
            if (Projectile.timeLeft < 597)
            {

                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height
                    , 29, 5f, 5f, 50, default(Color), 2f);

                dust.noGravity = true;

            }
            Projectile.rotation += 0.5f;
           
            if (Projectile.timeLeft == 0) 
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(0, 0), ModContent.ProjectileType<Storm1>(), 0, 0, Projectile.owner);
            }
        }
        int n1 = 1;
        
    }
}


