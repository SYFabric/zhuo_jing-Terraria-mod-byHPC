using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
namespace 灼镜.Projectiles
{
    public class rain : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 2;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.aiStyle = -1;
            Projectile.damage = 100;
        }
    }
}
