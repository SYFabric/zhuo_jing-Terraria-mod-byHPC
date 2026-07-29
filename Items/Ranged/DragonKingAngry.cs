using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;
/*龙王之怒
伤害32
击退2
暴击率10%
不消耗弹药5%
速度5
获取:渔夫0.0001%几率掉落
备注:发射子弹在鼠标区域内画一个∞形，持续10秒后消失，攻击到敌人也消失并给予敌人缓慢效果，10%几率发射火焰子弹
*/
namespace 灼镜.Items.Ranged
{
    class DragonKingAngry:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("龙王之怒");
            // // DisplayName.SetDefault("Dragon King Angry");
            //// Tooltip.SetDefault("渔夫大闹龙王庙后的产物");
        }
        public override void SetDefaults()
        {
            Item.noMelee = true;
            Item.damage = 1;
            Item.knockBack = 2f;
            Item.crit = 6;
            Item.useTime = 5;
            Item.useAnimation = 2;
            Item.DamageType = DamageClass.Ranged;
            Item.rare = 3;
            Item.useStyle = 5;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Projectiles.Zero>();
            Item.shootSpeed = 5f;
            Item.useAmmo = 97;
            Item.UseSound = SoundID.Item36;
            Item.scale = 2f;
            base.SetDefaults();
        }
        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return Main.rand.Next(20)<18;

        }
        public class Globalnpc : GlobalNPC
        {
            public override void OnKill(NPC npc)
            {
                base.OnKill(npc);
                if (npc.type == 369)
                {
                    if (Main.rand.Next(1000) == 0)
                    {
                        Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, Mod.Find<ModItem>("Water").Type, 1);
                    }
                }
            }
        }
	public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-5, 0);
        }


        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), Main.MouseWorld, new Vector2(5f, 0f).RotatedBy(0.2f), ModContent.ProjectileType<Projectiles.Water>(), 20, 5, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), Main.MouseWorld+new Vector2(0f,-10f), new Vector2(5f, 0f).RotatedBy(-0.2f), ModContent.ProjectileType<Projectiles.Water2>(), 20, 5, player.whoAmI); ;

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
    }
}



