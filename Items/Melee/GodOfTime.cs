using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace 灼镜.Items.Melee
{
    class GodOfTime : ModItem
    {
        int n2 = 0;
        int n1 = 593;
        
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("时间掌控神");
            Tooltip.SetDefault("时间的掌控神，为十神之一。传说拥有此剑就相当于拥有了天下。\n" +
                             "f1键可以将时间改为白天\n" +
                             "f2键可以将时间改为黑夜\n" +
                             "白天近战是秒天秒地的存在黑夜远程是刹神的存在");
        }
        
        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.Melee;
            Item.rare = ItemRarityID.Purple; // 13对应的是Purple
            Item.autoReuse = true;
            Item.width = 100;
            Item.height = 100;
            Item.damage = 100000;
            Item.useStyle = ItemUseStyleID.Swing; // 1 对应 Swing
            Item.knockBack = 15f;
            Item.useTime = 60;
            Item.useAnimation = 30;
            Item.shoot = ModContent.ProjectileType<Projectiles.TimeTrajectory>();
            Item.shootSpeed = 30f;
            Item.channel = true;
            Item.value = Item.sellPrice(999, 0, 0, 0);
            Item.noMelee = false;
        }
        
        public override bool AltFunctionUse(Player player)
        {
            return true;
        }
        
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2) // 右键
            {
                // 右键属性
                Item.shoot = ModContent.ProjectileType<Projectiles.TimeTrajectoryS>();
                Item.DamageType = DamageClass.Ranged;
                Item.useTime = 20; // 右键使用时间
                Item.useAnimation = 20;
                Item.damage = 948; // 右键伤害
                Item.crit = 86; // 右键暴击率
                Item.knockBack = 0f; // 右键无击退
                Item.UseSound = SoundID.Item5; // 右键音效
            }
            else // 左键
            {
                // 左键属性
                Item.shoot = ModContent.ProjectileType<Projectiles.TimeTrajectory>();
                Item.DamageType = DamageClass.Melee;
                Item.useTime = 2; // 1秒30次，60帧/30 = 2
                Item.useAnimation = 2;
                Item.damage = 593; // 左键伤害
                Item.crit = 31; // 左键暴击率
                Item.knockBack = 15f; // 左键击退
                Item.UseSound = SoundID.Item1; // 左键音效
            }
            return true;
        }
        
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            // 根据白天/黑夜调整伤害
            if (Main.dayTime)
            {
                // 白天增强近战伤害
                if (Item.DamageType == DamageClass.Melee)
                {
                    damage += 2.0f; // 增加200%伤害
                }
            }
            else
            {
                // 黑夜增强远程伤害
                if (Item.DamageType == DamageClass.Ranged)
                {
                    damage += 2.0f; // 增加200%伤害
                }
            }
        }
        
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2) // 右键
            {
                // 右键：玩家周围围绕30颗强化绿藻弹
                int projectileCount = 30;
                for (float r = 0f; r < MathHelper.TwoPi; r += MathHelper.TwoPi / projectileCount)
                {
                    Vector2 newVelocity = new Vector2((float)Math.Cos(r), (float)Math.Sin(r)) * 10f;
                    Projectile.NewProjectile(source, position, newVelocity, type, damage, knockback, player.whoAmI);
                }
            }
            else // 左键
            {
                // 左键：30等分的圆
                int projectileCount = 30;
                for (float r2 = 0f; r2 < MathHelper.TwoPi; r2 += MathHelper.TwoPi / projectileCount)
                {
                    Vector2 newVelocity2 = new Vector2((float)Math.Cos(r2), (float)Math.Sin(r2)) * 10f;
                    Projectile.NewProjectile(source, position, newVelocity2, type, damage, knockback, player.whoAmI);
                }
            }
            
            // 增加护甲穿透
            player.GetArmorPenetration(DamageClass.Generic) += 999999999;
            
            return false; // 返回false防止生成默认弹幕
        }
        
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPvp(player, target, hurtInfo);
            // 在PVP中击中敌人直接秒杀
            target.statLife = 0;
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendData(MessageID.SyncPlayer, -1, -1, null, target.whoAmI);
            }
            
            // 恢复25%伤害的生命值
            int healAmount = (int)(hurtInfo.Damage * 0.25f);
            player.statLife += healAmount;
            player.HealEffect(healAmount);
            
            // 增加护甲穿透
            player.GetArmorPenetration(DamageClass.Generic) += 999999999;
        }
        
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(player, target, hit, damageDone);
            
            // 恢复25%伤害的生命值
            int healAmount = (int)(damageDone * 0.25f);
            player.statLife += healAmount;
            player.HealEffect(healAmount);
            
            // 2%几率秒杀敌人
            if (Main.rand.NextFloat() < 0.02f)
            {
                target.life = 0;
                if (target.life <= 0)
                {
                    target.HitEffect(0, 10.0);
                    target.checkDead();
                }
            }
            
            // 增加护甲穿透
            player.GetArmorPenetration(DamageClass.Generic) += 999999999;
        }
        
        public override void UpdateInventory(Player player)
        {
            base.UpdateInventory(player);
            
            // 根据白天/黑夜给予不同效果
            if (Main.dayTime)
            {
                // 白天效果
                player.endurance += 0.45f; // 45%减伤
                
                // 免疫所有debuff
                for (int i = 0; i < Player.MaxBuffs; i++)
                {
                    if (player.buffType[i] > 0 && Main.debuff[player.buffType[i]] && !BuffID.Sets.NurseCannotRemoveDebuff[player.buffType[i]])
                    {
                        player.DelBuff(i);
                        i--;
                    }
                }
            }
            else
            {
                // 黑夜效果
                player.endurance += 0.15f; // 15%减伤
                player.AddBuff(BuffID.Invisibility, 2); // 隐身效果
                
                // 免疫所有debuff
                for (int i = 0; i < Player.MaxBuffs; i++)
                {
                    if (player.buffType[i] > 0 && Main.debuff[player.buffType[i]] && !BuffID.Sets.NurseCannotRemoveDebuff[player.buffType[i]])
                    {
                        player.DelBuff(i);
                        i--;
                    }
                }
            }
            
            // 增加20%近战伤害
            player.GetDamage(DamageClass.Melee) += 0.2f;
            
            // 增加护甲穿透
            player.GetArmorPenetration(DamageClass.Generic) += 999999999;
        }
        
        public override void HoldItem(Player player)
        {
            // 检测F1键 - 切换为白天
            if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.F1))
            {
                Main.time = 0; // 设置时间为白天开始
                Main.dayTime = true;
                Main.NewText("时间已切换为白天！", 255, 255, 0);
            }
            
            // 检测F2键 - 切换为黑夜
            if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.F2))
            {
                Main.time = 0; // 设置时间为黑夜开始
                Main.dayTime = false;
                Main.NewText("时间已切换为黑夜！", 0, 0, 255);
            }
        }
        
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "Last", 1);
            recipe.Register();
        }
    }
}