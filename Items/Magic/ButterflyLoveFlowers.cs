using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// 注意这里命名空间变了，多了个.Items
// 因为这个文件在Items文件夹，而读取图片的时候是根据命名空间读取的，如果写错了可能图片就读不到了
namespace 灼镜.Items.Magic
{

    // 保证类名跟文件名一致，这样也方便查找
    public class ButterflyLoveFlowers : ModItem {

        // 设置物品名字，描述的地方，这个函数需要记住
        public override void SetStaticDefaults() {

            // 这个是物品名字，也就是忽略游戏语言的情况下显示的文字
            // // DisplayName.SetDefault("Butterfly Love Flowers");
            // 推荐通过AddTranslation的方式添加其在切换到中文的时候显示中文名字
            // DisplayName.SetDefault("蝶恋花");

            // 物品的描述，加入换行符 '\n' 可以多行显示哦
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？
            // Tooltip.SetDefault("“枝上柳绵吹又少，天涯何处无芳草”");
        }

        public override void SetDefaults() {
            // 伤害！想都不要想，后面这个值随便改吧，但是不要超过2147483647
            // 不然…… 你试试就知道了
            Item.damage = 150;

            // 决定了这个武器的伤害属性，
            // melee 代表近战
            // ranged 代表远程
            // magic 代表膜法，不，魔法
            // summon 代表召唤
            // thrown 代表投掷
            Item.DamageType = DamageClass.Magic;

            // 物品的碰撞体积大小，可以与贴图无关，但是建议设为跟贴图一样的大小
            // 不然鬼知道会不会发生奇怪的事情
            Item.width = 70;
            Item.height = 26;

            // 攻击速度和攻击动画持续时间！
            // 这个数值越低越快，因为TR游戏速度每秒是60帧，这里的20就是
            // 20.0 / 60.0 = 0.333 秒挥动一次！也就是一秒三次
            // 一般来说我们要把这两个值设成一样，但也有例外的时候，我们以后会讲
            Item.useTime = 15;
            Item.useAnimation = 15;

            // 使用方式，这个值决定了武器使用时到底是按什么样的动画播放
            // 1 代表挥动，也就是剑类武器！
            // 2 代表像药水一样喝下去，emmmm这个放在剑上会不会很奇怪（吞
            // 3 代表像同志短剑一样刺x 出去
            // 4 唔，这个一般不是用在武器上的，想象一下生命水晶使用的时候的动作
            // 5 手持，枪、弓、法杖类武器的动作，用途最广
            Item.useStyle = 5;

            // 击退，你懂的，但是这个击退有个上限就是20，超过20击退效果跟20没什么区别
            // 后面的 'f' 表示这是个浮点数：8.25，但是这个'f'不可省略
            Item.knockBack = 5f;

            // 物品的价格，这里用sellPrice，也就是卖出物品的价格作为基准
            // 这件物品卖出时会获得 0白金 1金 60银 0铜 这么多的钱 （就这？
            Item.value = Item.sellPrice(0, 15, 0, 0);

            // 物品的稀有度，由-1到13越来越高，具体参考维基百科
            //https://terraria.gamepedia.com/Rarity 或者裙中世界的补充栏目
            Item.rare = 10;

            // 设置这个物品使用时发出的声音，以后会讲到怎么调出其他声音
            // 在这里我用的是普通的挥剑声音
            Item.UseSound = SoundID.Item21;

            // 决定了这个武器鼠标按住不放能不能一直攻击， true代表可以, false代表不行
            // （鼠标别按废了
            Item.autoReuse = true;

            Item.shoot = ModContent.ProjectileType<Projectiles.Butterfiy >();
            //item.shoot = ProjectileID.MonkStaffT2Ghast;
            Item.shootSpeed = 7f;
            Item.noMelee = true;
            Item.crit = 20;
            //item.useAmmo = AmmoID.Bullet;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {

            //int pro = new Projectile();
            Random ri = new Random();
            Random rf = new Random();
            int RI = ri.Next(-1,1);
            double RF = rf.NextDouble();
            float R = (RI + (float)RF);
            Vector2 M = Main.MouseWorld;
            Vector2 P = player.Center;
            Vector2 Z = M - P;
            Vector2 PV = (Z.ToRotation()+ (R * (MathHelper.Pi / 36.0f))).ToRotationVector2() * 5;
            float PVA = (float)Math.Atan2(PV.Y, PV.X);
            int PR = Projectile.NewProjectile(player.GetSource_ItemUse(Item), P, PV, type, damage, knockback, player.whoAmI);
            Main.projectile[PR].rotation += PVA;
            return false;
        }
        public override Vector2? HoldoutOffset()
        {
            // X坐标往里，Y坐标向上
            return new Vector2(-2, 0);
        }

        // 物品合成表的设置部分
        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            // 合成材料，需要10个泥土块
            recipe.AddIngredient(112, 1);
            recipe.AddIngredient(3467, 1);
            recipe.AddIngredient(1611, 1);
            recipe.AddIngredient(3467, 1);
            recipe.AddIngredient(1264, 1);
            recipe.AddTile(412);
            // 这样可以生成50个
            // recipe.SetResult(this, 50);

            // 把这个合成表装进tr的系统里
            recipe.Register();
        }
    }
}



