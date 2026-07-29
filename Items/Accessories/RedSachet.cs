using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.Localization;
//29,315,225,332
namespace 灼镜.Items.Accessories
{
    class RedSachet:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("红心香囊");
            Tooltip.SetDefault("缓慢恢复生命\n" + "增加生命上限");
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.rare = 7;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            base.UpdateAccessory(player, hideVisual);
            player.lifeRegen += 2;
            player.statLifeMax2 += 20;
        }
        public override void AddRecipes()
        {
            base.AddRecipes();
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(29, 1);
            recipe.AddIngredient(225, 5);
            recipe.AddIngredient(313, 5);


            recipe.AddTile(86);
            recipe.Register();
        }

    }
}


