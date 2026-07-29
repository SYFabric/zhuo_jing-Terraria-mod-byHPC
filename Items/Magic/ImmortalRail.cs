using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace 灼镜.Items.Magic
{
    public class ImmortalRail : ModItem {
        public override void SetStaticDefaults() {
            // // DisplayName.SetDefault("ImmortalRail");
            // DisplayName.SetDefault("不朽铁轨");
            Tooltip.SetDefault("“可悲的离水之鱼，这将是你第一次也是最后一次见到这伟大的铁轨”\n" + "处于该领域的敌怪只能受到来自该领域的伤害");
        }
        /*
        EZ：不灭铁轨
        法师
        面板伤害：85
        暴击率：50%
        较弱的击退
        极快速度
        消耗15魔力
        “可悲的离水之鱼，你将是第一次也是最后一次见到这伟大的铁轨。”
        材料
        铁轨x50，松露虫x10，机械矿车x1
        使用时在自身周围放置非实体铁轨，对范围内生物造成伤害，在与猪鲨战斗时，自身周围生成机械矿车为自己而战，
        机械矿车可帮玩家抵挡最高300伤害，抵挡伤害超过上限时矿车将爆炸，对一定范围内生物造成与武器面板伤害相同的伤害。
        */


        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 85;
            // 决定了这个武器的伤害属性，
            // melee 代表近战
            // ranged 代表远程
            // magic 代表膜法，不，魔法
            // summon 代表召唤
            // thrown 代表投掷
            Item.mana = 30;
            Item.DamageType = DamageClass.Magic;
            Item.width = 100;
            Item.height = 100;
            Item.useTime = 40;
            Item.useAnimation = 40;
            // 使用方式，这个值决定了武器使用时到底是按什么样的动画播放
            // 1 代表挥动，也就是剑类武器！
            // 2 代表像药水一样喝下去，emmmm这个放在剑上会不会很奇怪（吞
            // 3 代表像同志短剑一样刺x 出去
            // 4 唔，这个一般不是用在武器上的，想象一下生命水晶使用的时候的动作
            // 5 手持，枪、弓、法杖类武器的动作，用途最广
            Item.useStyle = 4;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(0, 32, 0, 0);
            Item.rare = 9;
            Item.UseSound = SoundID.Item8;
            Item.autoReuse = false;
            /*bool npc = NPC.AnyNPCs(370);
            if (npc == true)
            {
                item.shoot = mod.ProjectileType("Rail2");
            }
            else
            {
                item.shoot = mod.ProjectileType("Rail");
            }*/
            Item.shoot = Mod.Find<ModProjectile>("Rail").Type;
            Item.crit = 46;
            //NPC.AnyNPCs
        }
        public override bool CanUseItem(Player player)
        {
            bool npc = NPC.AnyNPCs(370);
            if (npc == true)
            {
                Item.shoot = Mod.Find<ModProjectile>("Rail").Type;
            }
            else
            {
                Item.shoot = Mod.Find<ModProjectile>("Rail").Type;
            }

            return base.CanUseItem(player);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 a = Main.MouseWorld;
            Vector2 b = Main.MouseWorld - a;
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), a, b, type, damage, knockback, player.whoAmI);
            


            return false;
        }
        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(2340, 50); 
            recipe.AddIngredient(2673, 10);
            recipe.AddIngredient(3353, 1);
            recipe.AddTile(134);
            recipe.Register();
        }
    }
}




