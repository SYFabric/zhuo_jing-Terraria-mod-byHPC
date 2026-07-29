using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using 灼镜.Utils;
using Microsoft.Xna.Framework;

namespace 灼镜.Items.Accessories
{
    [AutoloadEquip(EquipType.Wings)]
    public class SnowLionSoul : ModItem
    {
        // 创建一个ModPlayer来存储翅膀状态
        public class SnowLionSoulPlayer : ModPlayer
        {
            public bool isFastMode = false;
            
            public override void ResetEffects()
            {
                isFastMode = false;
            }
        }
        
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("SnowLionSoul");
            // DisplayName.SetDefault("雪域狮魂");

            Tooltip.SetDefault("增加移动速度，跳跃高度,免疫击退" + "\n大幅增加最大召唤数量" + "\n大幅增加生命和魔法" + "\n可悬停，可无限飞行" + "\n不消耗魔力" + "\n用隐藏/可见切换普通/光速模式");
        }
        
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 22;
            Item.height = 22;
            Item.accessory = true;
            Item.defense = 3333;
            Item.rare = 11;
            Item.value = Item.sellPrice(999, 0, 0, 0);
        }
        
        // 添加水平移动速度设置
        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            // 通过ModPlayer获取模式状态
            var modPlayer = player.GetModPlayer<SnowLionSoulPlayer>();
            
            if (modPlayer.isFastMode) // 光速模式
            {
                speed = 25f; // 更快的水平飞行速度
                acceleration = 3f; // 更快的水平加速度
            }
            else // 普通模式
            {
                speed = 12f; // 水平飞行速度
                acceleration = 1.5f; // 水平加速度
            }
        }
        
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            // 通过ModPlayer获取模式状态
            var modPlayer = player.GetModPlayer<SnowLionSoulPlayer>();
            
            if (modPlayer.isFastMode) // 光速模式
            {
                ascentWhenRising = 3f; // 更快的上升速度
                ascentWhenFalling = 1.5f; // 更快的下降速度
                maxCanAscendMultiplier = 2f; // 更大的上升倍数
                maxAscentMultiplier = 3f; // 更大的上升速度倍数
                constantAscend = 0.3f; // 更快的恒定上升速度
            }
            else // 普通模式
            {
                ascentWhenRising = 1.5f; // 上升速度
                ascentWhenFalling = 0.8f; // 下降速度
                maxCanAscendMultiplier = 1.5f; // 最大上升倍数
                maxAscentMultiplier = 2f; // 最大上升速度倍数
                constantAscend = 0.15f; // 恒定上升速度
            }
        }
        
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            base.UpdateAccessory(player, hideVisual);
            
            // 通过ModPlayer存储模式状态
            var modPlayer = player.GetModPlayer<SnowLionSoulPlayer>();
            modPlayer.isFastMode = !hideVisual; // hideVisual为false时光速模式
            
            player.wingTimeMax = 180;
            player.wingTime = player.wingTimeMax;
            
            if (hideVisual) // 普通模式
            {
                player.maxRunSpeed += 4f;
                player.runAcceleration += 1f;
            }
            else // 光速模式
            { 
                player.maxRunSpeed += 45f;
                player.runAcceleration += 5f;
            }
            
            player.maxMinions += 9999;
            player.noKnockback = true;
            player.manaRegen += 999;
            player.manaCost -= 1;
            player.statManaMax2 += 9999999;
            player.lifeRegen += 999;
            player.lifeRegenTime += 999;
            player.jumpSpeedBoost = 1f;
            player.jumpBoost = true;
            
            // 添加悬停功能
            if (player.controlDown && player.controlJump && !player.mount.Active)
            {
                player.velocity.Y = player.velocity.Y * 0.9f; // 减缓下落速度实现悬停
                if (Math.Abs(player.velocity.Y) < 0.5f)
                {
                    player.velocity.Y = 0f; // 完全悬停
                }
            }
            
            if (player.velocity.Length() > 5)
            {
                Dust dust = Dust.NewDustDirect(player.position, player.width, player.height,
                MyDustId.BlueMagic, -player.velocity.X, -player.velocity.Y, 100, Color.White, 2.5f);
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