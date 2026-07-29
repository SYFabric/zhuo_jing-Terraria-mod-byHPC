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
    public class moon : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 155;
            Projectile.knockBack = 0;
            Projectile.penetrate = 20;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 58;
            Projectile.height = 58;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.timeLeft = 540;
            Projectile.tileCollide = false;
            Projectile.scale = 1.2f;
            Projectile.aiStyle = 27;
            Main.projFrames[Projectile.type] = 2;

        }
        public override void AI()
        {
            Projectile.frameCounter++;
           
            if (Projectile.frameCounter % 7 == 0)
            {
                
                Projectile.frameCounter = 0;
              
                Projectile.frame++;
                Projectile.frame %= 2;
            }
            base.AI();
            NPC target = null;
          
            float distanceMax = 500f;
            foreach (NPC npc in Main.npc)
            {
                
                if (npc.active && !npc.friendly)
                {
                   
                    float currentDistance = Vector2.Distance(npc.Center, Projectile.Center);
                    
                    if (currentDistance < distanceMax)
                    {
                        
                        distanceMax = currentDistance;
                        target = npc;
                    }
                }

            }
            if (target != null && Projectile.timeLeft % 10 < 1)
            {
                Vector2 toTarget = target.Center - Projectile.Center;
                toTarget.Normalize();
                toTarget *= 6f;
                toTarget = toTarget.RotatedBy(Main.rand.NextFloatDirection() * 0.3f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.velocity * 4f,
            toTarget, Mod.Find<ModProjectile>("moon2").Type, 100, 5f, Projectile.owner, target.whoAmI);
            }
        }
    }
}


