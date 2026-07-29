/*
 * 这是一个基本枪械类武器的例子
 */

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// 注意这里命名空间变了，多了个.Items
// 因为这个文件在Items文件夹，而读取图片的时候是根据命名空间读取的，如果写错了可能图片就读不到了
// 跟那把剑一样，后面我就不说了
namespace 灼镜.Items.Ranged
{
    // 保证类名跟文件名一致，这样也方便查找
    public class Ruins : ModItem {


        // 设置物品名字，描述的地方
        public override void SetStaticDefaults() {
            base.SetStaticDefaults();

            // 这个是物品名字，也就是忽略游戏语言的情况下显示的文字
            // // DisplayName.SetDefault("Ruins");
            // 推荐通过AddTranslation的方式添加其在切换到中文的时候显示中文名字
            // DisplayName.SetDefault("废墟");

            // 物品的描述，加入换行符 '\n' 可以多行显示哦
            // // Tooltip.SetDefault("It's really a bow");
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？
            Tooltip.SetDefault("一座纪念碑\n" + "还有一件事，不管你信不信，这真的是把弓");
        }

        // 最最最重要的物品基本属性部分
        public override void SetDefaults() {
            // 伤害！知道该做什么了吧，后面这个值随便改吧，但是不要超过2147483647
            // 不然…… 你试试就知道了
            Item.damage = 20;

            // 击退，你懂的，但是这个击退有个上限就是20.0f，超过20击退效果跟20没什么区别
            // 后面的 'f' 表示这是个小数，0.25
            Item.knockBack = 5.0f;

            // 物品的基础暴击几率，比正常物品少了 4% 呢
            Item.crit = 26;

            // 物品的稀有度，由-1到13越来越高，具体参考维基百科或者我的博客
            Item.rare = 3;

            // 攻击速度和攻击动画持续时间！
            // 这个数值越低越快，因为TR游戏速度每秒是60帧，这里的10就是
            // 10.0 / 60.0 = 0.1666... 秒使用1次！也就是一秒6次
            // 一般来说我们要把这两个值设成一样，但也有例外的时候，我们以后会讲
            Item.useTime = 5;
            Item.useAnimation = 20;

            // 使用方式，这个值决定了武器使用时到底是按什么样的动画播放
            // 1 代表挥动，也就是剑类武器！
            // 2 代表像药水一样喝下去，emmmm这个放在剑上会不会很奇怪（吞
            // 3 代表像同志短剑一样刺x 出去
            // 4 唔，这个一般不是用在武器上的，想象一下生命水晶使用的时候的动作
            // 5 手持，枪、弓、法杖类武器的动作，用途最广，这里就用它
            Item.useStyle = 5;

            // 决定了这个武器鼠标按住不放能不能一直攻击， true代表可以
            // （我就是要按废你的鼠标！
            Item.autoReuse = false;

            // 决定了这个武器的伤害属性，
            // melee 代表近战
            // ranged 代表远程
            // magic 代表膜法，不，魔法
            // summon 代表召唤
            // thrown 代表投掷
            Item.DamageType = DamageClass.Ranged;

            // 物品的价格，这里用sellPrice，也就是卖出物品的价格作为基准
            Item.value = Item.sellPrice(0, 2, 0, 0);

            // 设置这个物品使用时发出的声音，以后会讲到怎么调出其他声音
            // 在这里我用的是开枪的声音
            Item.UseSound = SoundID.Item5;

            // 物品的碰撞体积大小，可以与贴图无关，但是建议设为跟贴图一样的大小
            // 不然鬼知道会不会发生奇怪的事情（无所谓的）
            Item.width = 24;
            Item.height = 24;

            // 让它变小一点
            Item.scale = 0.5f;

            // 最大堆叠数量，唔，对于一般武器来说，即使你堆了99个，使用的时候还是只有一个的效果
            Item.maxStack = 1;

            //-------------------------------------------------------------------------
            // 接下来就是枪械武器独特的属性

            // noMelee代表这个武器使用的时候贴图会不会造成伤害
            // 如果你希望开枪的时候你的手枪还能敲在敌人头上就把它设为false
            // 反正我不希望：（，就当枪本身没有伤害吧
            Item.noMelee = true;

            // 决定枪射出点什么和射出的速度的量
            // 这里我让枪射出子弹，并且以 （7像素 / 帧） 的速度射出去
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 70f;

            // 选择这个枪射出（的时候消耗什么作为弹药，这里选择子弹
            // 你也可以删（或者注释）掉这一句，这样枪就什么都不消耗了
            //【重要】如果设置了消耗什么弹药，那么之前shoot设置的值就会被弹药物品的属性所覆盖
            // 也就是说，你到底射出的是什么就由弹药决定了！
            Item.useAmmo = 40;


            // 好了，到这里差不多就是一个普通的枪需要填写的属性了
            // 至于更高级的枪怎么制作，嘿嘿，往后看吧。
        }


        // 控制这把枪使用时候的重写函数
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            return true;
        }
        public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-10, +2);
        }


        // 物品合成表的设置部分
        // 我没有写，这部分由你写
        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(96, 1);
            recipe1.AddIngredient(324, 1);
            recipe1.AddIngredient(40, 50);
            recipe1.AddIngredient(51, 4);
            recipe1.AddIngredient(39, 4);
            // 以及在工作台旁边
            recipe1.AddTile(18);
            recipe1.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(800, 1);
            recipe2.AddIngredient(324, 1);
            recipe2.AddIngredient(40, 50);
            recipe2.AddIngredient(51, 4);
            recipe2.AddIngredient(39, 4);
            // 以及在工作台旁边
            recipe2.AddTile(18);
            recipe2.Register();
        }
    }
}


