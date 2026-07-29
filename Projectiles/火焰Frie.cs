using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;
using 灼镜.Utils;
using Microsoft.Xna.Framework;

namespace 灼镜.Projectiles
{
    class 火焰Frie : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 14;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.damage = 13;
            Projectile.timeLeft = 300;
        }
        public override void AI()
        {
            base.AI();
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X)+1.57f;
            var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, MyDustId.Fire, 0, 0, 120, Color.White, 1.5f);
            dust.noGravity = true;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // New tModLoader uses NPC.HitModifiers. Original code attempted
            // to modify damage/knockback/crit via old ref parameters.
            // Conservatively keep default behavior here; move complex
            // logic to OnHitNPC or reintroduce when semantics are clarified.
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(24, 300);
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
            {
                var dust = Dust.NewDustDirect(Projectile.Center, Projectile.width, Projectile.height, MyDustId.Fire, 0, 0, 120, Color.White, 2f);
                dust.noGravity = true;
            }
           

            base.OnKill(timeLeft);
        }
    }
}
