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
    class TimeTrajectory : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("TT");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.scale = 1.5F;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.aiStyle = 27;
            Projectile.timeLeft = 3000;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.damage = 1047483648;
        }
        public override void AI()
        {
            base.AI();
            if (Main.player[Projectile.owner].channel)
            {
                // 获取弹幕持有者
                Player player = Main.player[Projectile.owner];
                // 从玩家到达鼠标位置的单位向量
                Vector2 unit = Vector2.Normalize(Main.MouseWorld - player.Center);
                // 随机角度
                float rotaion = unit.ToRotation();
                // 调整玩家转向以及手持物品的转动方向
                player.direction = Main.MouseWorld.X < player.Center.X ? -1 : 1;
                player.itemRotation = (float)Math.Atan2(rotaion.ToRotationVector2().Y * player.direction,
                    rotaion.ToRotationVector2().X * player.direction);
                // 玩家保持物品使用动画
                player.itemTime = 2;
                player.itemAnimation = 2;
                // 从弹幕到达鼠标位置的单位向量
                Vector2 unit2 = Vector2.Normalize(Main.MouseWorld - Projectile.Center);
                // 让弹幕缓慢朝鼠标方向移动
                Projectile.velocity = unit2 * 30;
            }
            else
            {
                // 如果玩家放弃吟唱就慢慢消失
                if (Projectile.timeLeft > 30)
                    Projectile.timeLeft = 30;
                // 返回函数这样就不会执行下面的攻击代码
                return;
            }
            

        }


    }
}



    
    

