using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace 灼镜.Projectiles
{
    class Storm1:ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 54;
            Projectile.height = 22;
            Projectile.timeLeft = 1200;
            Projectile.aiStyle = -1;
            Main.projFrames[Projectile.type] = 6;
            Projectile.damage = 0;
            Projectile.friendly = true;
        }
        int n1 = 0;
        public override void AI()
        {
            base.AI();
            Projectile.frameCounter++;
            n1++;
            if (Projectile.frameCounter == 8)
            {
               
                Projectile.frameCounter = 0;
                
                Projectile.frame++;

                if (Projectile.frame == 6) {
                    Projectile.frame = 1;
                }
                   

            }
            /*Random r = new Random();
          
            float RNumber = r.Next(20, -20);*/
            if (n1 == 10)
            {
                int n2=Main.rand.Next(3);
                if (n2 == 0)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(10, 20), new Vector2(0, 15), ModContent.ProjectileType<Projectiles.rain>(), 100, 0, Projectile.owner);
                }
                if (n2 == 1)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(-10, 20), new Vector2(0, 15), ModContent.ProjectileType<Projectiles.rain>(), 100, 0, Projectile.owner);
                }
                if (n2 == 2)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(0, 20), new Vector2(0, 15), ModContent.ProjectileType<Projectiles.rain>(), 100, 0, Projectile.owner);
                }
                n1 = 0;
            }
        }
    }
}


