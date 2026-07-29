using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace 灼镜.Projectiles
{
    class FTHJ2 : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("FTHJ2");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            AIType = 343;
            Projectile.timeLeft = 1800;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.damage = 485887767;
            Projectile.penetrate = 90;
        }
        public override void AI()
        {
            // 火焰粒子特效
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height,41, 0f, 0f, 100, default(Color), 3f);
            // 粒子特效不受重力
            dust.noGravity = true;
        }

    }
}



    
    

