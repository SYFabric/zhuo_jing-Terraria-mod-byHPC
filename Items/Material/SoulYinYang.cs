using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.DataStructures;

namespace 灼镜.Items.Material
{
    /*合成地点:精金熔炉/钛金熔炉
合成材料:光明之魂×2暗影之魂×2
暗影碎块×1光明碎块×1*/
    class SoulYinYang :ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Soul of YinYang");
            // DisplayName.SetDefault("阴阳之魂");
            // Tooltip.SetDefault("精炼的光暗元素");
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 8));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.ItemIconPulse[Item.type] = true;
            ItemID.Sets.ItemNoGravity[Item.type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 0;
            Item.width = 22;
            Item.height = 22;
            Item.maxStack = 999;
            Item.rare = 8;
        }
       
        public override bool GrabStyle(Player player)
        {
            Vector2 vectorItemToPlayer = player.Center - Item.Center;
            Vector2 movement = -vectorItemToPlayer.SafeNormalize(default(Vector2)) * 0.1f;
            Item.velocity = Item.velocity + movement;
            Item.velocity = Collision.TileCollision(Item.position, Item.velocity, Item.width, Item.height);
            return true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(100);
            recipe.AddIngredient(528, 1);
            recipe.AddIngredient(520, 50);
            recipe.AddIngredient(521, 50);
            recipe.AddIngredient(527, 1);

            // 以及在工作台旁边
            recipe.AddTile(134);
            recipe.Register();
        }
    }
}

