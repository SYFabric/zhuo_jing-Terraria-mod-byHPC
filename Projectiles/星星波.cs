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
    class 星星波:ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 0;
            Projectile.knockBack = 2f;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.width = 90;
            Projectile.height = 34;
        }
        public override void AI()
        {
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);
            base.AI();
        }
        public override bool CanHitPlayer(Player target)
        {
            target.AddBuff(24, 300);
            target.AddBuff(20, 300);
            target.AddBuff(33, 300);
            target.AddBuff(31, 120);
            return base.CanHitPlayer(target);
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);

            for (int i = 0; i < 25; i++)
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.YellowTrans, 0, 0, 120, Color.White, 1.5f);
            }
        }
    }
}
