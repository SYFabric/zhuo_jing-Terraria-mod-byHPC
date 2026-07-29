using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace 灼镜.NPCs
{
    class 七分剑体 : ModNPC
    {
        public override void SetChatButtons(ref string button, ref string button2)
        {
            base.SetChatButtons(ref button, ref button2);
            // DisplayName.SetDefault("七分剑体");
        }
        public override void SetDefaults()
        {
            NPCID.Sets.TrailCacheLength[NPC.type] = 20;
            NPCID.Sets.TrailingMode[NPC.type] = 2;
            base.SetDefaults();
            NPC.lifeMax = 4400;
            NPC.damage = 40;
            NPC.defDefense = 10;
            NPC.knockBackResist = 0;
            NPC.friendly = false;
            NPC.aiStyle = 0;
            NPC.boss = true;
            Music = MusicID.Boss1;
            NPC.HitSound = SoundID.NPCDeath19;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = false;
            NPC.width = 68;
            NPC.height = 68;
        }

        private enum NPCState
        {

            i1, i2, i3, i4, i5, i6, i7, i8, i9, i10
        }
        private NPCState State
        {
            get { return (NPCState)(int)NPC.ai[0]; }
            set { NPC.ai[0] = (int)value; }
        }
        private void SwitchTo(NPCState state)
        {
            State = state;
        }
        int time = 0;
        int bool1 = 0;
        int n1 = 0;
        bool kill = true;
        Player target = null;
        Vector2 targetpos = new Vector2(0, 0);
        public override void AI()
        {
            if (NPC.life <= NPC.lifeMax * 0.02)
            {


                SwitchTo(NPCState.i10);
                time++;
                if (kill)
                {
                    NPC.dontTakeDamage = true;
                    kill = false;

                }
                if (time == 30)
                {

                    Main.NewText("你很强，但是你没我强", Color.Blue);
                }
                if (time == 120)
                {

                    Main.NewText("因为以后的我，会彻底抹杀掉你的意志与肉体", Color.Blue);
                }
                if (time == 210)
                {

                    Main.NewText("你终将成为一具干尸", Color.Blue);
                }
                if (time == 250)
                {
                    NPC.dontTakeDamage = false;
                }
            }
            Player player = Main.player[NPC.target];
            switch (State)
            {
                case NPCState.i1:
                    {
                        NPC.dontTakeDamage = true;
                        time++;
                        if (bool1 == 0)
                        {
                            Main.NewText("凡人，你们惊动我了", Color.Yellow);
                            bool1 = 1;
                        }
                        if (time == 10)
                        {
                            Main.NewText("你们要为此付出代价", Color.Red);
                        }
                        if (time == 20)
                        {
                            SwitchTo(NPCState.i2);
                            time = 0;
                            NPC.dontTakeDamage = false;
                        }

                        break;
                    }
                case NPCState.i2:
                    {
                        time++;
                        NPC.rotation += 0.3f;
                        target = player;
                        if (time == 27)
                        {
                            targetpos = target.position;
                        }

                        if (time == 30 && n1 <= 3)
                        {
                            n1++;
                            time = 0;
                            SwitchTo(NPCState.i3);
                        }
                        break;
                    }
                case NPCState.i3:
                    {
                        NPC.rotation += 0.4f;
                        time++;

                        Vector2 totarget = targetpos - NPC.position;
                        totarget.Normalize();
                        totarget *= 12;
                        NPC.velocity = totarget;
                        if (NPC.position == targetpos || time == 30)
                        {
                            for (float r = 0; r < MathHelper.TwoPi; r += MathHelper.TwoPi / 8f)
                            {
                                NPC.velocity = new Vector2(0, 0);
                                float rand = Main.rand.Next(6);
                                float velocity = 10 + rand;
                                Vector2 newproj = new Vector2((float)Math.Cos(r), (float)Math.Sin(r)) * 16;
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.position, newproj, ModContent.ProjectileType<Projectiles.剑体弹幕>(), 10, 3f, NPC.releaseOwner);
                            }
                            if (n1 <= 3)
                            {
                                time = 0;
                                SwitchTo(NPCState.i2);
                            }
                            if (n1 > 3 && NPC.life < NPC.lifeMax * 0.2)
                            {
                                time = 0;
                                n1 = 0;
                                SwitchTo(NPCState.i4);
                            }
                            if (n1 > 3 && NPC.life < NPC.lifeMax * 0.6 && NPC.life >= NPC.lifeMax * 0.2f)
                            {
                                time = 0;
                                n1 = 0;
                                SwitchTo(NPCState.i5);
                            }
                            if (n1 > 3 && NPC.life >= NPC.lifeMax * 0.6)
                            {
                                time = 0;
                                n1 = 0;
                                SwitchTo(NPCState.i6);
                            }
                        }
                        break;
                    }
                case NPCState.i5:
                    {
                        NPC.rotation += 0.2f;
                        if (NPC.position != player.position + new Vector2(280f, 0f))
                        {
                            Vector2 toplr = player.position + new Vector2(280f, 0f) - NPC.position;
                            toplr.Normalize();
                            toplr *= 25;
                            NPC.velocity = toplr;
                        }
                        if (NPC.position == player.position + new Vector2(280f, 0f))
                        {
                            NPC.velocity = new Vector2(0, 0);
                            NPC.Center = player.position + new Vector2(280f, 0f);
                        }

                        time++;
                        if (time >= 30)
                        {
                            NPC.velocity = new Vector2(-20f, 0f);

                        }
                        if (time > 30 && time % 6 == 0)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.position, new Vector2(0, 10), ModContent.ProjectileType<Projectiles.剑体弹幕>(), 10, 3f, NPC.releaseOwner);
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.position, new Vector2(0, -10), ModContent.ProjectileType<Projectiles.剑体弹幕>(), 10, 3f, NPC.releaseOwner);
                        }
                        if (time == 70)
                        {
                            time = 0;
                            SwitchTo(NPCState.i2);
                        }
                        break;
                    }
                case NPCState.i6:
                    {
                        time++;
                        float t = (float)Main.time * 0.1f;

                        // 目标位置，宽2，高5的椭圆 + 顺时针旋转45度角
                        var targetPos = player.Center + new Vector2(8 * (float)Math.Cos(t), 8 * (float)Math.Sin(t)).RotatedBy(0.785f) * 50f;
                        NPC.velocity = (targetPos - NPC.Center);
                        Vector2 totarget = player.position - NPC.position;
                        totarget.Normalize();
                        totarget *= 18;
                        if (time % 10 == 0)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.position, totarget, ModContent.ProjectileType<Projectiles.剑体弹幕>(), 10, 3f, NPC.releaseOwner);
                        }
                        if (time == 180)
                        {
                            time = 0;
                            SwitchTo(NPCState.i2);
                        }
                        break;
                    }
                case NPCState.i4:
                    {
                        time++;
                        NPC.rotation += 0.6f;
                        float rand1 = Main.rand.Next(36);
                        if (time % 8 == 0)
                        {

                            for (float r = 0; r < MathHelper.TwoPi; r += MathHelper.TwoPi / rand1)
                            {
                                NPC.velocity = new Vector2(0, 0);
                                float rand = Main.rand.Next(6);
                                float velocity = 10 + rand;
                                Vector2 newproj = new Vector2((float)Math.Cos(r), (float)Math.Sin(r)) * velocity;
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.position, newproj, ModContent.ProjectileType<Projectiles.剑体弹幕>(), 15, 3f, NPC.releaseOwner);
                            }



                        }
                        if (time == 48)
                        {
                            for (float r = 0; r < MathHelper.TwoPi; r += MathHelper.TwoPi / 8)
                            {
                                NPC.velocity = new Vector2(0, 0);
                                float rand = Main.rand.Next(6);
                                float velocity = 10 + rand;
                                Vector2 newproj = new Vector2((float)Math.Cos(r), (float)Math.Sin(r)) * velocity;
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.position, newproj, ModContent.ProjectileType<Projectiles.星星波>(), 24, 3f, NPC.releaseOwner);
                            }
                            time = 0;
                            SwitchTo(NPCState.i2);
                        }

                        break;
                    }
            }
            base.AI();
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture2D13 = TextureAssets.Npc[NPC.type].Value;

            // 获取NPC的帧矩形
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            // 使用drawColor参数而不是lightColor
            Color color26 = drawColor;
            color26 = NPC.GetAlpha(color26);

            SpriteEffects effects = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            // 绘制残影轨迹
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                // 计算轨迹透明度
                float progress = (float)(NPCID.Sets.TrailCacheLength[NPC.type] - i) / NPCID.Sets.TrailCacheLength[NPC.type];
                Color color27 = color26 * 0.5f * progress;

                Vector2 position = NPC.oldPos[i] + NPC.Size / 2f - Main.screenPosition;
                position.Y += NPC.gfxOffY;

                // 使用NPC.oldRot[i]获取正确的旋转角度
                float rotation = NPC.oldRot[i];

                Main.spriteBatch.Draw(texture2D13, position, rectangle, color27,
                    rotation, origin2, NPC.scale, effects, 0f);
            }

            // 绘制NPC主体
            Vector2 drawPosition = NPC.Center - Main.screenPosition;
            drawPosition.Y += NPC.gfxOffY;

            // 使用NPC.GetAlpha(drawColor)获取正确的颜色
            Main.spriteBatch.Draw(texture2D13, drawPosition, rectangle,
                NPC.GetAlpha(drawColor), NPC.rotation, origin2, NPC.scale, effects, 0f);

            return false; // 返回false表示不覆盖原版绘制
        }
    }
    public class 掉落 : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
            if (npc.type == ModContent.NPCType<NPCs.七分剑体>())
            {
                Item.NewItem(npc.GetSource_Loot(), npc.position, 188, 5 + Main.rand.Next(8));
                Item.NewItem(npc.GetSource_Loot(), npc.position, 73, 22 + Main.rand.Next(15));


            }
        }



    }
}


