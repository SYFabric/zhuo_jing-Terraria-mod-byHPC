using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace 灼镜.Projectiles
{
    public class kulou : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.damage = 75;
            Projectile.knockBack = 0;
            Projectile.penetrate = 20;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 540;
            Projectile.scale = 1.4f;
            Projectile.aiStyle = 27;
            base.SetDefaults();
        }
        public override void AI()
        {
            base.AI();
             
            if (Projectile.timeLeft < 597)
            {

                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height
                    , Utils.MyDustId.Fire, 5f, 5f, 50, default(Color), 1.5f);

                dust.noGravity = true;

            }
        }


    }
}
