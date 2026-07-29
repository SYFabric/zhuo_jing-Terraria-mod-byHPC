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
    class Star:ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 75;
            Projectile.knockBack = 0;
            Projectile.penetrate = 20;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.timeLeft = 540;
            Projectile.tileCollide = false;
            Projectile.scale = 1.2f;
            Projectile.aiStyle = 27;
        }
        public override void AI()
        {
            base.AI();
            if (Projectile.timeLeft < 300) ;
            if (Projectile.timeLeft < 597)
            {
                
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height
                    , MyDustId.PinkYellowBubble, 5f, 5f, 50, default(Color), 1.5f);
                
                dust.noGravity = true;

            }
        }
    }
}
