using Microsoft.Xna.Framework;
using Mono.Cecil;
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
    public class DragonSpring : ModItem {

        // 设置物品名字，描述的地方，这个函数需要记住
        public override void SetStaticDefaults() {

            // 这个是物品名字，也就是忽略游戏语言的情况下显示的文字
            // // DisplayName.SetDefault("DragonSpring");
            // 推荐通过AddTranslation的方式添加其在切换到中文的时候显示中文名字
            // DisplayName.SetDefault("龙泉");

            // 物品的描述，加入换行符 '\n' 可以多行显示哦
            // 同理，我们加一个中文的翻译（？？？我们不本来就是中国人？
            // Tooltip.SetDefault("“从天而降一条傻龙”");
        }
        /*龙泉
        438伤害
        暴击32%
        击退弱
        速度稍快
        材料：圣神钉30 破碎英雄剑1  蓝宝石20   飞翔之魂10 力量之魂10 弧光剑1  附魔剑1
        环境：邪恶祭坛
        备注：击中敌人后从天而降一条傻龙将其击杀
        介绍：我不是龙王*/
        public override bool AltFunctionUse(Player player)
        {
            return true;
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
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;

            // 物品的碰撞体积大小，可以与贴图无关，但是建议设为跟贴图一样的大小
            // 不然鬼知道会不会发生奇怪的事情
            Item.width = 100;
            Item.height = 100;

            // 攻击速度和攻击动画持续时间！
            // 这个数值越低越快，因为TR游戏速度每秒是60帧，这里的20就是
            // 20.0 / 60.0 = 0.333 秒挥动一次！也就是一秒三次
            // 一般来说我们要把这两个值设成一样，但也有例外的时候，我们以后会讲

            // 使用方式，这个值决定了武器使用时到底是按什么样的动画播放
            // 1 代表挥动，也就是剑类武器！
            // 2 代表像药水一样喝下去，emmmm这个放在剑上会不会很奇怪（吞
            // 3 代表像同志短剑一样刺x 出去
            // 4 唔，这个一般不是用在武器上的，想象一下生命水晶使用的时候的动作
            // 5 手持，枪、弓、法杖类武器的动作，用途最广
            Item.useStyle = ItemUseStyleID.Swing;

            // 击退，你懂的，但是这个击退有个上限就是20，超过20击退效果跟20没什么区别
            // 后面的 'f' 表示这是个浮点数：8.25，但是这个'f'不可省略
            Item.knockBack = 3f;

            // 物品的价格，这里用sellPrice，也就是卖出物品的价格作为基准
            // 这件物品卖出时会获得 0白金 1金 60银 0铜 这么多的钱 （就这？
            Item.value = Item.sellPrice(0, 26, 0, 0);

            // 物品的稀有度，由-1到13越来越高，具体参考维基百科
            //https://terraria.gamepedia.com/Rarity 或者裙中世界的补充栏目
            Item.rare = ItemRarityID.Yellow;

            // 设置这个物品使用时发出的声音，以后会讲到怎么调出其他声音
            // 在这里我用的是普通的挥剑声音
            Item.UseSound = SoundID.Item1;

            // 决定了这个武器鼠标按住不放能不能一直攻击， true代表可以, false代表不行
            // （鼠标别按废了
            Item.autoReuse = true;
            //暴击
            Item.crit = 23;
        }
         public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.shoot = Mod.Find<ModProjectile>("DS1").Type;
                Item.shootSpeed = 1f;
                Item.useTime = 30;
                Item.useAnimation = 30;
            }
            else
            {
                Item.shoot = Mod.Find<ModProjectile>("DS").Type;
                Item.shootSpeed = 1f;
                Item.useTime = 8;
                Item.useAnimation = 8;
            }
            return base.CanUseItem(player);
        }
        /*bool a = true;
        public override void OnHitNPC(Player player, NPC target, int damage, float knockBack, bool crit)
        {
           bool a = false;
           if (a == false)
            {
                item.shoot = mod.ProjectileType("DS");
                item.shootSpeed = 1f;
                a = true;
            }
           else
            {
                item.shoot = ProjectileID.None;
                item.shootSpeed = 0;

            }
        }*/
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
                Vector2 a = Main.MouseWorld;
                a -= new Vector2(0f, 700f);
                Vector2 vec = Main.MouseWorld - a;
                Vector2 finalVec = (vec.ToRotation()).ToRotationVector2() * 30;
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), a, finalVec, type, damage, knockback, player.whoAmI);
            }
            return false;

        }
        /*NPC target = null;
        // 最大寻敌距离为1000像素
        float distanceMax = 1000f;
        foreach (NPC npc in Main.npc)
        {
            // 如果npc活着且敌对
            if (npc.active && !npc.friendly)
            {
                // 计算与玩家的距离
                float currentDistance = Vector2.Distance(npc.Center, player.Center);
                // 如果npc距离比当前最大距离小
                if (currentDistance < distanceMax)
                {
                    // 就把最大距离设置为npc和玩家的距离
                    // 并且暂时选取这个npc为距离最近npc
                    distanceMax = currentDistance;
                    target = npc;
                }
            }
        }
        // 如果找到符合条件的npc
        if (target != null)
        {
            //position -= new Vector2(0f, 400f);
            Vector2 a = Main.MouseWorld;
            a -= new Vector2(0f, 700f);
            Vector2 vec = Main.MouseWorld - a;
            Vector2 finalVec = (vec.ToRotation()).ToRotationVector2() * 20;
            // 射出去！
            //position -= new Vector2(0f, 300f);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), a, finalVec, type, damage, knockback, player.whoAmI);
        }*/


        // 物品合成表的设置部分
        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            // 材料：圣神30 破碎英雄剑1  蓝宝石20   飞翔之魂10 力量之魂10 弧光剑1  附魔剑1
            recipe.AddIngredient(ItemID.HallowedBar, 30);
            recipe.AddIngredient(ItemID.BrokenHeroSword, 1);
            recipe.AddIngredient(ItemID.Sapphire, 20);
            recipe.AddIngredient(ItemID.SoulofFlight, 10);
            recipe.AddIngredient(ItemID.SoulofMight,10);
            recipe.AddIngredient(ItemID.Arkhalis, 1);
            recipe.AddIngredient(ItemID.EnchantedSword, 1);
            // 以及在工作台旁边
            // 生成1个这种物品
            recipe.AddTile(TileID.MythrilAnvil);
            // 这样可以生成50个
            // recipe.SetResult(this, 50);

            // 把这个合成表装进tr的系统里
            recipe.Register();
        }
    }
}



