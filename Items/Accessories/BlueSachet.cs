using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
namespace 灼镜.Items.Accessories
{
    class BlueSachet:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("蓝花香囊");
            // Tooltip.SetDefault("缓慢恢复魔力\n增加魔力上限");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.rare = 5;
            
        }
        public override void AddRecipes()
        {
            base.AddRecipes();

            Recipe recipe = CreateRecipe();
           
            recipe.AddIngredient(109, 1);
            recipe.AddIngredient(225, 5);
            recipe.AddIngredient(314, 5);

           
            recipe.AddTile(86);
            recipe.Register();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            base.UpdateAccessory(player, hideVisual);
            player.manaRegen += 10;
            player.statManaMax2 += 20;
        }

    }
}
