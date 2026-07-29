using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// 注意这里命名空间变了，多了个.Items
// 因为这个文件在Items文件夹，而读取图片的时候是根据命名空间读取的，如果写错了可能图片就读不到了
namespace 灼镜.Items.Material {

    // 保证类名跟文件名一致，这样也方便查找
    public class Last : ModItem {

        // 设置物品名字，描述的地方，这个函数需要记住
        public override void SetStaticDefaults() {

            // 这个是物品名字，也就是忽略游戏语言的情况下显示的文字
            // // DisplayName.SetDefault("Last");
            // 推荐通过AddTranslation的方式添加其在切换到中文的时候显示中文名字
            // DisplayName.SetDefault("灵墟碎片");

            // 物品的描述，加入换行符 '\n' 可以多行显示哦
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？
            // Tooltip.SetDefault("宇宙的灵气在其中旋转");
        }

        public override void SetDefaults() {
            Item.width = 100;
            Item.height = 100;
            Item.value = Item.sellPrice(999, 0, 0, 0);
            Item.rare = 11;
            Item.maxStack = 999;
        }

        // 物品合成表的设置部分
        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            // 合成材料，需要10个泥土块
            recipe.AddIngredient(3467, 999);
            // 这样可以生成50个
            // recipe.SetResult(this, 50);

            // 把这个合成表装进tr的系统里
            recipe.Register();
        }
    }
}

