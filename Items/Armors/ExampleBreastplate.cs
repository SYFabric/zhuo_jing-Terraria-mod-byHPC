using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// 确保这个文件一定要放在Items/Armors/文件夹里，与命名空间匹配
// 这个套装的贴图来自ExampleMOD
namespace 灼镜.Items.Armors {
    // 注意这里，这是C#里面的一个神奇的语法
    // 作用是给一个类附加一个属性
    // 比如这里就是给这个类附加一个装备样式为头盔的属性，这样TML就会把它识别成头盔
    [AutoloadEquip(EquipType.Body)]
    public class ExampleBreastplate : ModItem {
        // 设置物品描述的地方
        public override void SetStaticDefaults() {
            base.SetStaticDefaults();
            // SetDefaults也可以不写
            // DisplayName.SetDefault("神童之庇护");
            /*Tooltip.SetDefault("神童给宁拜个早年嗷"
                + "\n免疫绝大部分debuff（包括但不限于混沌杖的混沌效果，肉山的恐惧效果）"
                + "\n增加巨量生命上限"
                + "\n极大幅增加回血能力");*/
        }

        public override void SetDefaults() {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(999, 0, 0, 0);
            Item.rare = 11;
            // 装备的防御值
            Item.defense = 3333;
        }

        public override void UpdateEquip(Player player) {
            // 免疫灼伤debuff
            player.buffImmune[20] = true;
            player.buffImmune[22] = true;
            player.buffImmune[23] = true;
            player.buffImmune[24] = true;
            player.buffImmune[25] = true;
            player.buffImmune[30] = true;
            player.buffImmune[31] = true;
            player.buffImmune[32] = true;
            player.buffImmune[33] = true;
            player.buffImmune[35] = true;
            player.buffImmune[36] = true;
            player.buffImmune[37] = true;
            player.buffImmune[38] = true;
            player.buffImmune[39] = true;
            player.buffImmune[44] = true;
            player.buffImmune[46] = true;
            player.buffImmune[47] = true;
            player.buffImmune[67] = true;
            player.buffImmune[68] = true;
            player.buffImmune[69] = true;
            player.buffImmune[70] = true;
            player.buffImmune[80] = true;
            player.buffImmune[88] = true;
            player.buffImmune[94] = true;
            player.buffImmune[103] = true;
            player.buffImmune[120] = true;
            player.buffImmune[137] = true;
            player.buffImmune[144] = true;
            player.buffImmune[156] = true;
            player.buffImmune[160] = true;
            player.buffImmune[163] = true;
            player.buffImmune[164] = true;
            player.buffImmune[169] = true;
            player.buffImmune[192] = true;
            player.buffImmune[194] = true;
            player.buffImmune[195] = true;
            player.buffImmune[196] = true;
            player.buffImmune[197] = true;
            player.buffImmune[198] = true;


            // 增加生命上限50
            player.statLifeMax2 += 3333;

            // 增加2点生命恢复，虽然看起来不多，其实在游戏里还挺可观的
            player.lifeRegen += 1000;
        }

        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "Last", 1);
            recipe.Register();
        }
    }
}


