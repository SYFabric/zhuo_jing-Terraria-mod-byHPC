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
    class Water:ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.damage = 0;
            Projectile.friendly = true;
            Projectile.height = 8;
            Projectile.width = 8;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            base.SetDefaults();
        }
        int n1 = Main.rand.Next(10);
        public override void AI()
        {

            if (n1 == 0)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.Fire, 0, 0, 255, default(Color), 3f);
                dust.noGravity = true;
                dust.velocity *= 0;


            }
            else
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.BlueMagic, 0, 0, 255, default(Color), 3f);
                dust.noGravity = true;
                dust.velocity *= 0;
            }
            Projectile.velocity = Projectile.velocity.RotatedBy(0.05f);



        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            target.AddBuff(ModContent.BuffType<Buff.slow>(), 600);
            if (n1 == 0)
            {
                target.AddBuff(24, 600);
            }
        }

    }
}
