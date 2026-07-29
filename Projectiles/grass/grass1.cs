using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace 灼镜.Projectiles.grass
{
    class grass1:ModProjectile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.aiStyle = -1;
            Projectile.damage = 155;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.friendly = true;
            Projectile.width = 16;
            Projectile.height = 24;
            
            Projectile.timeLeft = 1500;
        }
        int n1 = 0;

        public override void AI()
        {
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;
            base.AI();
            n1++;
            if (n1 % 120 == 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(0f, 0f), ModContent.ProjectileType<Projectiles.grass.grass4>(), 100, 5f, Projectile.owner);
            }
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height
                     , Utils.MyDustId.PinkBrightBubble, 5f, 5f, 50, default(Color), 1.5f);

            dust.noGravity = true;

        }
        Vector2 v1= new Vector2(20f,0f);
        Vector2 v3 = new Vector2(0f, 0f);
        Vector2 v2 = new Vector2(10f, 0f);
        int n2 = 0;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            for (int i = 0; i <= 2; i++)
            {

                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center + v1, v2, ModContent.ProjectileType<Projectiles.grass.grass2>(), damageDone, hit.Knockback, Projectile.owner);
                v1 = new Vector2(-20f, 0f);
                v2 = new Vector2(-7f, 0f);

            }

        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type];
            int y3 = num156 * Projectile.frame;
            Rectangle rectangle = new Rectangle(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i += 3)
            {
                Color color27 = color26;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.spriteBatch.Draw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0f);
            }
            Main.spriteBatch.Draw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}


