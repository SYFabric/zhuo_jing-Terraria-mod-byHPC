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
    class Butterfiy : ModProjectile
    {
        private bool directionSet = false;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Butterfiy");
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.width = 44;
            Projectile.height = 50;
            Projectile.scale = 1.2f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            //projectile.aiStyle = 27;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.damage = 485887767;
            Projectile.penetrate = 90;
            AIType = -1;


        }
        public override void AI()
        {
            //projectile.position -= projectile.velocity * 0.4f;
            //projectile.velocity.X -= 10f;
            //projectile.rotation += PVA;
            //projectile.position -= new Vector2(10f, 5.0f);
            //projectile.rotation += 10f

            //if (Projectile.velocity.Length() > 0.1f)
            //{
            // 根据水平方向设置精灵方向
            if (!directionSet)
            {
                if (Projectile.velocity.X < 0)
                {
                    Projectile.spriteDirection = -1;
                    Projectile.rotation += MathHelper.Pi;
                }
                else
                {
                    Projectile.spriteDirection = 1;
                    Projectile.rotation += 0f;
                }
                directionSet = true;
            }
            //}


            // 粒子特效
            Dust dust = Dust.NewDustDirect(Projectile.position, 30, 30, 21, 0f, 0f, 100, default, 2f);
            dust.noGravity = true;

            //弹幕动画

            Projectile.frameCounter++;
            if (Projectile.frameCounter == 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame == 4)
                    Projectile.frame = 0;
            }

        }

    }
}

