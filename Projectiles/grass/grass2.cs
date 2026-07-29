using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace 灼镜.Projectiles.grass
{
    class grass2:ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.damage = 70;
            Projectile.timeLeft = 1600;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.width = 2;
            Projectile.height = 2;
         
            Projectile.tileCollide = false;
           
        }
        int n1 = 0;
        int n2 = 0;
        Vector2 to = new Vector2(0f,0f);
        NPC target = null;
       
        public override void AI()
        {
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;
            base.AI();
            n2++;
            if (n2 >= 60) {
                Projectile.friendly = true;
            }
            n1++;
            foreach (var npc in Main.npc)
            {
                float dis = Vector2.Distance(npc.Center, Projectile.Center);
                if (npc.active && !npc.friendly&&dis<1000&& npc.type != NPCID.TargetDummy)
                {
                    target = npc;
                    if (n1 >= 60)
                    {
                        n1 = 60;

                    }
                    if (n1 == 60)
                    {
                        Vector2 to = target.Center - Projectile.Center;
                        if (to.Length() == 0) ;
                        to /= to.Length();
                        to *= 15;
                        Projectile.velocity = to;
                    }

                }
                
            }

                    
                    /*Vector2 to= npc.Center -projectile.Center;
                    if (to.Length() == 0) ;
                    to /= to.Length();
                    to *= 15;
                    

                
                    projectile.velocity = to;*/
            }
           
        }
    }

