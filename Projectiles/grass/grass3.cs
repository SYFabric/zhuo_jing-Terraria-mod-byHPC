using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
namespace 灼镜.Projectiles.grass
{
    class grass3:ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 300;
            Projectile.knockBack = 20f;
            Projectile.friendly = true;
            Main.projFrames[Projectile.type] = 2;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.tileCollide = false;
            Projectile.width = 18;
            Projectile.height = 36;
          
        
        }
        public override void AI()
        {

            base.AI();
            Player player = Main.player[Projectile.owner];
          
            if (player.direction == 1) 
            {
                Projectile.frame = 0;
               
                Projectile.Center = player.Center + new Microsoft.Xna.Framework.Vector2(15, 0);
            }
            else 
            {
                Projectile.Center = player.Center + new Microsoft.Xna.Framework.Vector2(-25, 0);
                Projectile.frame = 1;
            }
        }
    }
}
