using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace 灼镜.Items
{
    public class X : ModItem
    {
        public override void SetStaticDefaults()
        {
            // // DisplayName.SetDefault("X");
            // DisplayName.SetDefault("试验物品");
            // Tooltip.SetDefault("0");
        }
        


        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 831987315;
            // 决定了这个武器的伤害属性，
            // melee 代表近战
            // ranged 代表远程
            // magic 代表膜法，不，魔法
            // summon 代表召唤
            // thrown 代表投掷
            Item.mana = 30;
            Item.DamageType = DamageClass.Magic;
            Item.width = 22;
            Item.height = 24;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.scale = 2f;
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
            Item.shoot = Mod.Find<ModProjectile>("X").Type;
            Item.crit = 46;
            //NPC.AnyNPCs
        }
        /*public override bool CanUseItem(Player player)
        {
            bool npc = NPC.AnyNPCs(370);
            if (npc == true)
            {
                item.shoot = mod.ProjectileType("Rail");
            }
            else
            {
                item.shoot = mod.ProjectileType("Rail");
            }

            return base.CanUseItem(player);
        }*/
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 a = Main.MouseWorld;
            Vector2 b = Main.MouseWorld - a;
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), a, b, type, damage, knockback, player.whoAmI);



            return false;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(Mod, "Last", 1);
            recipe.AddTile(134);
            recipe.Register();
        }
    }
}



