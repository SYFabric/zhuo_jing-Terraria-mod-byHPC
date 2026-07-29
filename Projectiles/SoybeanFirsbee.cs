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
    class SoybeanFirsbee : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 54;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.knockBack = 5;
            Projectile.aiStyle = 3;
            Projectile.height = 21;
            Projectile.width = 21;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 10;
            Projectile.timeLeft = 300;
        }
        public override void AI()
        {
            base.AI();
            if (Projectile.timeLeft < 300) ;
            if (Projectile.timeLeft < 597)
            {
                // 火焰粒子特效
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height
                    , MyDustId.Fire, 5f, 5f, 50, default(Color), 1.5f);
                // 粒子特效不受重力
                dust.noGravity = true;

            }
        }
    }
}
