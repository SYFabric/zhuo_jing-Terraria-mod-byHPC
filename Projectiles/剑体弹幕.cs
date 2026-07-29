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
    class 剑体弹幕:ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 15;
            Projectile.knockBack = 5;
            Projectile.hostile = true;
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.friendly = false;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
        }
        public override void AI()
        {
            base.AI();
            var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.YellowTrans, 0, 0, 120, Color.White, 1.5f);
            dust.noGravity = true;
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 0.785f;
        }
    }
}
