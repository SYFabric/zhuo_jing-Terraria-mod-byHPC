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
    class DS : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("DS");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            //projectile.aiStyle = 27;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.damage = 188;
            Projectile.penetrate = 90;
            AIType = -1;

        }
        public override void AI()
        {
            // 火焰粒子特效
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height,56, 0f, 0f, 100, default, 3f);
            // 粒子特效不受重力
            dust.noGravity = true;
            Main.projFrames[Projectile.type] = 4;
            //projectile.position -= new Vector2(10f, 5.0f);
            //projectile.rotation += 10f;
            // 累加计时器
            Projectile.frameCounter++;
            // 当计时器经过了5帧
            if (Projectile.frameCounter == 5)
            {
                // 重置计时器
                Projectile.frameCounter = 0;
                // 选择下一帧动画
                Projectile.frame++;
                // 当动画的下一帧不存在的时候
                if (Projectile.frame == 4)
                    Projectile.frame = 0;    // 调到第一帧
            }

        }

    }
}



    
    

