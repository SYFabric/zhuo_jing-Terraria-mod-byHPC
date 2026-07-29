using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace 灼镜.Items.Accessories
{
    public class BlueStone : ModItem
    {
        // 物品名字设置
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("BlueStone");
            // DisplayName.SetDefault("碧蓝石");
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？'
            Tooltip.SetDefault("增加移动速度，跳跃高度" + "\n增加1格召唤栏" + "\n免疫掉落伤害" + "\n允许玩家二段跳" + "\n用隐藏/可见切换模式");
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            base.UpdateAccessory(player, hideVisual);
            if (hideVisual)
            {
                player.maxRunSpeed += 2.2f;
            }
            else
            {
                player.maxRunSpeed += 3.5f;
                player.runAcceleration += 0.9f;
            }
            player.maxRunSpeed += 4;
            player.maxMinions += 1;
            player.jumpSpeedBoost = 2.6f;
            player.jumpBoost = true;
            player.GetJumpState(ExtraJump.TsunamiInABottle).Enable();
            /* tModPorter Suggestion: Call Enable() if setting this to true, otherwise call Disable(). */;
            player.noFallDmg = true;
        }
        // 物品基本信息设置
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.width = 22;
            Item.height = 22;
            Item.defense = 2;
            Item.rare = 3;
            Item.value = Item.sellPrice(0, 5, 0, 0);
        }
        // 物品合成方式设置
        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(177, 10);
            recipe1.AddIngredient(2431, 20);
            recipe1.AddIngredient(126, 5);
            recipe1.AddIngredient(1250, 1);
            recipe1.AddIngredient(285, 1);
            recipe1.AddIngredient(173, 10);
            recipe1.AddTile(114);
            recipe1.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(177, 10);
            recipe2.AddIngredient(2431, 20);
            recipe2.AddIngredient(126, 5);
            recipe2.AddIngredient(1251, 1);
            recipe2.AddIngredient(285, 1);
            recipe2.AddIngredient(173, 10);
            recipe2.AddTile(114);
            recipe2.Register();

            Recipe recipe3 = CreateRecipe();
            recipe3.AddIngredient(177, 10);
            recipe3.AddIngredient(2431, 20);
            recipe3.AddIngredient(126, 5);
            recipe3.AddIngredient(1252, 1);
            recipe3.AddIngredient(285, 1);
            recipe3.AddIngredient(173, 10);
            recipe3.AddTile(114);
            recipe3.Register();

            Recipe recipe4 = CreateRecipe();
            recipe4.AddIngredient(177, 10);
            recipe4.AddIngredient(2431, 20);
            recipe4.AddIngredient(126, 5);
            recipe4.AddIngredient(3250, 1);
            recipe4.AddIngredient(285, 1);
            recipe4.AddIngredient(173, 10);
            recipe4.AddTile(114);
            recipe4.Register();

            Recipe recipe5 = CreateRecipe();
            recipe5.AddIngredient(177, 10);
            recipe5.AddIngredient(2431, 20);
            recipe5.AddIngredient(126, 5);
            recipe5.AddIngredient(3251, 1);
            recipe5.AddIngredient(285, 1);
            recipe5.AddIngredient(173, 10);
            recipe5.AddTile(114);
            recipe5.Register();
        
            Recipe recipe6 = CreateRecipe();
            recipe6.AddIngredient(177, 10);
            recipe6.AddIngredient(2431, 20);
            recipe6.AddIngredient(126, 5);
            recipe6.AddIngredient(3252, 1);
            recipe6.AddIngredient(285, 1);
            recipe6.AddIngredient(173, 10);
            recipe6.AddTile(114);
            recipe6.Register();
        
        }
    }
}

