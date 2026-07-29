using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using 灼镜.Utils;

namespace 灼镜.Projectiles
{
    public class moon2 : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.timeLeft = 100;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 100;
            Projectile.hostile = false;
        }
        public override void AI()
        {
            base.AI();
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (target.active)
            {
                
                Vector2 targetVec = target.Center - Projectile.Center;
                targetVec.Normalize();
               
                targetVec *= 6f;
                
                Projectile.velocity = (Projectile.velocity * 30f + targetVec) / (31f);
            }
            Lighting.AddLight(Projectile.position, 0.5f, 0.5f, 0.5f);
            
            for (int i = 0; i < 3; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.BlueIce, 0, 0, 100, Color.Blue, 1f);
                d.position = Projectile.Center - Projectile.velocity * i / 3f;
                d.velocity *= 0.2f;
                d.noGravity = true;
                d.scale = (float)Main.rand.Next(90, 110) * 0.014f;
            }
        }
    }
}
