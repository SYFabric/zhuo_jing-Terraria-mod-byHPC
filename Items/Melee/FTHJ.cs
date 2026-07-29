using Microsoft.Xna.Framework;
using System;
using System.Security.Policy;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// 注意这里命名空间变了，多了个.Items
// 因为这个文件在Items文件夹，而读取图片的时候是根据命名空间读取的，如果写错了可能图片就读不到了
namespace 灼镜.Items.Melee
{

    // 保证类名跟文件名一致，这样也方便查找
    public class FTHJ : ModItem
    {

        // 设置物品名字，描述的地方，这个函数需要记住
        public override void SetStaticDefaults()
        {

            // 这个是物品名字，也就是忽略游戏语言的情况下显示的文字
            // // DisplayName.SetDefault("FTHJ");
            // 推荐通过AddTranslation的方式添加其在切换到中文的时候显示中文名字
            // DisplayName.SetDefault("方天画戟");

            // 物品的描述，加入换行符 '\n' 可以多行显示哦
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？
            Tooltip.SetDefault("左右键切换魔法/近战模式" + "\n大丈夫生于天地间，岂能郁郁久居人下！");
        }
        public override void SetDefaults()
        {
            // 伤害！想都不要想，后面这个值随便改吧，但是不要超过2147483647
            // 不然…… 你试试就知道了
            Item.damage = 99999999;

            // 决定了这个武器的伤害属性，
            // melee 代表近战
            // ranged 代表远程
            // magic 代表膜法，不，魔法
            // summon 代表召唤
            // thrown 代表投掷
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;

            // 物品的碰撞体积大小，可以与贴图无关，但是建议设为跟贴图一样的大小
            // 不然鬼知道会不会发生奇怪的事情
            Item.width = 100;
            Item.height = 100;

            // 攻击速度和攻击动画持续时间！
            // 这个数值越低越快，因为TR游戏速度每秒是60帧，这里的20就是
            // 20.0 / 60.0 = 0.333 秒挥动一次！也就是一秒三次
            // 一般来说我们要把这两个值设成一样，但也有例外的时候，我们以后会讲
            Item.useTime = 5;
            Item.useAnimation = 5;

            // 使用方式，这个值决定了武器使用时到底是按什么样的动画播放
            // 1 代表挥动，也就是剑类武器！
            // 2 代表像药水一样喝下去，emmmm这个放在剑上会不会很奇怪（吞
            // 3 代表像同志短剑一样刺x 出去
            // 4 唔，这个一般不是用在武器上的，想象一下生命水晶使用的时候的动作
            // 5 手持，枪、弓、法杖类武器的动作，用途最广
            Item.useStyle = 5;

            // 击退，你懂的，但是这个击退有个上限就是20，超过20击退效果跟20没什么区别
            // 后面的 'f' 表示这是个浮点数：8.25，但是这个'f'不可省略
            Item.knockBack = 10.25f;

            // 物品的价格，这里用sellPrice，也就是卖出物品的价格作为基准
            // 这件物品卖出时会获得 0白金 1金 60银 0铜 这么多的钱 （就这？
            Item.value = Item.sellPrice(999, 0, 0, 0);

            // 物品的稀有度，由-1到13越来越高，具体参考维基百科
            //https://terraria.gamepedia.com/Rarity 或者裙中世界的补充栏目
            Item.rare = 13;

            // 设置这个物品使用时发出的声音，以后会讲到怎么调出其他声音
            // 在这里我用的是普通的挥剑声音
            Item.UseSound = SoundID.Item4;

            // 决定了这个武器鼠标按住不放能不能一直攻击， true代表可以, false代表不行
            // （鼠标别按废了
            Item.autoReuse = true;
            Item.shoot = Mod.Find<ModProjectile>("FTHJ2").Type;
            Item.CloneDefaults(ItemID.Spear);


            //item.useAmmo = AmmoID.Bullet;
        }
        public override bool AltFunctionUse(Player player)
        {
            return true;
        } //这个是可以右键使用此武器。
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                // 右键使用 - 近战攻击
                Item.DamageType = DamageClass.MeleeNoSpeed;  // 如果不需要攻击速度缩放
                                                             // 或者使用 DamageClass.Melee 如果需要攻击速度缩放
                Item.UseSound = SoundID.Item1;
                Item.shoot = ModContent.ProjectileType<Projectiles.FTHJ2>();
                Item.shootSpeed = 0;
                Item.useTime = 20;
                Item.useAnimation = 20;
                Item.mana = 0;
                Item.noUseGraphic = true;
                Item.autoReuse = false;
            }
            else
            {
                // 左键使用 - 魔法攻击
                Item.DamageType = DamageClass.Magic;
                Item.UseSound = SoundID.Item4;
                Item.shoot = ModContent.ProjectileType<Projectiles.FTHJ1>();
                Item.shootSpeed = 50f;
                Item.useTime = 5;
                Item.useAnimation = 5;
                Item.mana = 10;
                Item.noUseGraphic = false;
                Item.autoReuse = true;
            }
            return base.CanUseItem(player);
        }

        public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-15, +5);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Vector2 b = Main.MouseWorld - player.Center;
                // i的值从-1到1（包含1）
                for (int i = -12; i <= 12; i++)
                {
                    Vector2 c = (b.ToRotation() + i * MathHelper.Pi / 12.0f).ToRotationVector2() * 16;
                    // 射出去！
                    Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, c, type, damage, knockback, player.whoAmI);
                }
            }
            else
            {
                Vector2 plrToMouse = Main.MouseWorld - player.Center;
                float r = (float)Math.Atan2(plrToMouse.Y, plrToMouse.X);
                Vector2 vec = Main.MouseWorld - position;
                Vector2 finalVec = (vec.ToRotation() + r).ToRotationVector2() * 10f;
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, finalVec, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
        // 物品合成表的设置部分
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            // 合成材料，需要10个泥土块
            recipe.AddIngredient(Mod, "Last", 1);
            // 这样可以生成50个
            // recipe.SetResult(this, 50);

            // 把这个合成表装进tr的系统里
            recipe.Register();
        }
    }
}




