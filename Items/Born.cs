
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using 灼镜.Buff;
namespace 灼镜.Items
{
    class Born:ModItem


    {
        public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-5, 0);
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("冲锋号");
            Tooltip.SetDefault("勇敢牛马，不怕困难\n"+"使用后需放置于背包中刷新cd");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 0;
            Item.useStyle = 2;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.noMelee = true;
            Item.rare = 5;
            
        
        }
        int n1 = 0;

        public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {

            if (n1 == 0) {
                Main.LocalPlayer.AddBuff(ModContent.BuffType<horn>(), 420);
                n1 = 1;


            }
                
            
 


                    return base.UseItem(player);

        }
        public override void UpdateInventory(Player player)
        {
            if (n1 >= 1) {
                n1++;
            
            }
            if (n1 == 3600) {
                n1 = 0;
            }
            base.UpdateInventory(player);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(178, 20);
            recipe.AddIngredient(Mod, "SoulYinYang", 5);
            recipe.AddTile(134);
            recipe.Register();
        }
    }
}


