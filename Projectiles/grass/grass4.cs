using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
namespace 灼镜.Projectiles.grass
{
    class grass4:ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 100;
            Projectile.knockBack = 5f;
            Projectile.friendly = true;
            Projectile.width = 32;
            Projectile.height=32;
            Projectile.timeLeft = 540;
            Projectile.DamageType = DamageClass.Throwing;
            Main.projFrames[Projectile.type] = 4;
        }
        int n1 = 0;
        public override void AI()
        {
            Projectile.frameCounter++;
            // 当计时器经过了5帧
            if (Projectile.frameCounter == 5)
            {
                // 重置计时器
                Projectile.frameCounter = 0;
                // 选择下一帧动画
                Projectile.frame++;

                if (Projectile.frame == 4) {
                    Projectile.frameCounter = 0;
                    Projectile.frame = 0;
                }
                   
            }
            base.AI();
           
            Player player = Main.player[Projectile.owner];
            if (Projectile.Hitbox.Intersects(player.Hitbox)) {
              
                    player.statLife += 10;
                   


                

                Projectile.timeLeft = 0;
            
            
            }
        }


    }
}
