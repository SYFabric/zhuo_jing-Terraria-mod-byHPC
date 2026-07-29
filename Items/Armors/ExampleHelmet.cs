using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// 确保这个文件一定要放在Items/Armors/文件夹里，与命名空间匹配
// 这个套装的贴图来自ExampleMOD
namespace 灼镜.Items.Armors
{
    // 注意这里，这是C#里面的一个神奇的语法
    // 作用是给一个类附加一个属性
    // 比如这里就是给这个类附加一个装备样式为头盔的属性，这样TML就会把它识别成头盔
    [AutoloadEquip(EquipType.Head)]
    public class ExampleHelmet : ModItem {
        // 设置物品描述的地方 
        public override void SetStaticDefaults() {
            // DisplayName.SetDefault("小布之馈赠");
            Tooltip.SetDefault("这个滑稽的背面是湿的" +
                "\n“整个宇宙将为你闪烁”");
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(999, 0, 0, 0);
            Item.rare = 11;
            Item.defense = 3333;
            //Lighting.AddLight(player.Center, 255, 255f, 0f);
        }

        // 重点来了，IsArmorSet这个重写函数用来判断身上的物品能不能组成一件完整套装
        // 比如这里我需要让头盔，胸甲，护腿全部都是模板装备的才能算是套装
        public override bool IsArmorSet(Item head, Item body, Item legs) {
            return body.type == Mod.Find<ModItem>("ExampleBreastplate").Type && legs.type == Mod.Find<ModItem>("ExampleLeggings").Type;
        }

        // 如果在上面的函数中玩家被判定穿上了模板套装，那么就会在这里执行其效果
        public override void UpdateArmorSet(Player player) {
            // 套装描述，就是鼠标移上去最底下现实的套装效果
            Lighting.AddLight(player.Center, 255, 255f, 0f);
            player.setBonus = "进一步增加回血速度，吸取红心范围增大" +
                "\n增加10%伤害减免";
            player.endurance += 2.0f;
            player.lifeRegen += 200;
            player.lifeMagnet = true;
            // 加点特技
            player.armorEffectDrawShadow = true;
        }


        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "Last", 1);
            recipe.Register();
        }
    }
}


