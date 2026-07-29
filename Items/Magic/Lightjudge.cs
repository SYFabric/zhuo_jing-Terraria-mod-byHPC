using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace 灼镜.Items.Magic
{
    public class Lightjudge : ModItem {
        public override void SetStaticDefaults() {
            // // DisplayName.SetDefault("Lightjudge");
            // DisplayName.SetDefault("拂晓之审判");
            Item.staff[Item.type] = true;
            // Tooltip.SetDefault("东曦既驾，审判开始");
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 60;
            // 决定了这个武器的伤害属性，
            // melee 代表近战
            // ranged 代表远程
            // magic 代表膜法，不，魔法
            // summon 代表召唤
            // thrown 代表投掷
            Item.mana = 8;
            Item.DamageType = DamageClass.Magic;
            Item.width = 62;
            Item.height = 62;
            Item.useTime = 30;
            Item.useAnimation = 30;
            // 使用方式，这个值决定了武器使用时到底是按什么样的动画播放
            // 1 代表挥动，也就是剑类武器！
            // 2 代表像药水一样喝下去，emmmm这个放在剑上会不会很奇怪（吞
            // 3 代表像同志短剑一样刺x 出去
            // 4 唔，这个一般不是用在武器上的，想象一下生命水晶使用的时候的动作
            // 5 手持，枪、弓、法杖类武器的动作，用途最广
            Item.useStyle = 5;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = 4;
            Item.UseSound = SoundID.Item9;
            Item.autoReuse = true;
            Item.shoot = Mod.Find<ModProjectile>("Light").Type;
            Item.shootSpeed = 1f;
            Item.crit = 10;
            Item.noMelee = true;
        }
        public override Vector2? HoldoutOffset()
        {
            // X坐标往里移动15像素，Y坐标向下移动5像素
            return new Vector2(-10, +10);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // 计算玩家中心到鼠标的向量，Main.MouseWorld就是鼠标在世界的位置
            float x = 15f;
            float x1 = 0.5f * x;
            float x2 = 0.866f * x;
            float x3 = 0.999f * x;
            float x4 = 0.001f * x;
            Vector2 a1 = Main.MouseWorld;
            Vector2 a = a1 - new Vector2(x3 * x, x4 * x);
            Vector2 b = a1 - new Vector2(x2 * x, x1 * x);
            Vector2 c = a1 - new Vector2(x1 * x, x2 * x);
            Vector2 d = a1 - new Vector2(-x4 * x, x3 * x);
            Vector2 e = a1 - new Vector2(-x1 * x, x2 * x);
            Vector2 f = a1 - new Vector2(-x2 * x, x1 * x);
            Vector2 g = a1 - new Vector2(-x3 * x, -x4 * x);
            Vector2 h = a1 - new Vector2(-x2 * x, -x1 * x);
            Vector2 i = a1 - new Vector2(-x1 * x, -x2 * x);
            Vector2 j = a1 - new Vector2(x4 * x, -x3 * x);
            Vector2 k = a1 - new Vector2(x1 * x, -x2 * x);
            Vector2 l = a1 - new Vector2(x2 * x, -x1 * x);
            int y = 20;
            //Vector2 finalVec = (a.ToRotation()).ToRotationVector2() * 30;
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), a, ((a1 - a).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), b, ((a1 - b).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), c, ((a1 - c).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), d, ((a1 - d).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), e, ((a1 - e).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), f, ((a1 - f).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), g, ((a1 - g).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), h, ((a1 - h).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), i, ((a1 - i).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), j, ((a1 - j).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), k, ((a1 - k).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), l, ((a1 - l).ToRotation()).ToRotationVector2() * y, type, damage, knockback, player.whoAmI);
            // 计算玩家到鼠标的向量弧度
            // 五个散射弹幕 分别偏移 -10 -5 0 5 10 度
            // 5度 = pi/36 弧度
            /*for (int i = -6; i <= 5; i++)
            {
                // 发射向量的弧度，给原来的弧度加了一些偏移：-2*5 = -10， -1*5 = -5 ...
                float r2 = r + i * MathHelper.Pi / 6f;
                Vector2 shootVel = r2.ToRotationVector2() * 10;
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, shootVel, type, damage, knockBack, player.whoAmI);
            }*/
            return false;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            /*recipe.AddIngredient(75, 100);
            recipe.AddIngredient(520, 50);
            recipe.AddIngredient(521, 50);
            recipe.AddIngredient(549, 50);
            recipe.AddIngredient(547, 50);
            recipe.AddIngredient(548, 50);*/
            recipe.AddIngredient(Mod, "SoulYinYang", 10);
            recipe.AddIngredient(3261, 30);
            recipe.AddIngredient(531, 1);
            recipe.AddIngredient(3787, 1);
            //recipe.AddIngredient(495, 1);
            recipe.AddIngredient(1931, 1);
            recipe.AddIngredient(2622, 1);
            //recipe.AddIngredient(mod, "Peasgun", 1);

            // 以及在工作台旁边
            recipe.AddTile(134);
            recipe.Register();
        }
    }
}



