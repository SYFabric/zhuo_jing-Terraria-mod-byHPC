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
    // 比如这里就是给这个类附加一个装备样式为护腿的属性，这样TML就会把它识别成护腿
    [AutoloadEquip(EquipType.Legs)]
    public class ExampleLeggings : ModItem {
        // 设置物品描述的地方
        public override void SetStaticDefaults() {
            // DisplayName.SetDefault("模板护腿");
            Tooltip.SetDefault("这是一个被魔改了的护腿"
                + "\n玩家在移动的时候增加5%全部伤害");
        }

        public override void SetDefaults() {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Orange;

            // 防御+12
            Item.defense = 3333;
        }

        public override void UpdateEquip(Player player) {
            // 如果玩家的速度的值大于一定值，也就是玩家在移动
            if (player.velocity.Length() > 0.05f) {
                // 就增加全部伤害
                player.GetDamage(DamageClass.Melee) += 0.05f;
                player.GetDamage(DamageClass.Ranged) += 0.05f;
                player.GetDamage(DamageClass.Magic) += 0.05f;
                player.GetDamage(DamageClass.Summon) += 0.05f;
                player.GetDamage(DamageClass.Throwing) += 0.05f;
            }
        }

        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "Last", 1);
            recipe.Register();
        }
    }
}


