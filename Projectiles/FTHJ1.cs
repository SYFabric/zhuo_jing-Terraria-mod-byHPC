using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace 灼镜.Projectiles
{
    class FTHJ1 : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("FTHJ1");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            //projectile.aiStyle = 27;
            Projectile.timeLeft = 1800;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.damage = 485887767;
            Projectile.penetrate = 90;
            AIType = -1;
        }
        public override void AI()
        {
            // 火焰粒子特效
            /*Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height,56, 0f, 0f, 100, default, 3f);
            // 粒子特效不受重力
            dust.noGravity = true;*/
        }

    }
}



    
    

