using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace 灼镜.Items.Melee
{
    class Cards:ModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // // DisplayName.SetDefault("Cards");
            // DisplayName.SetDefault("卡牌");
            // Tooltip.SetDefault("为什么全是一个花色？或许是画师偷懒了");
        }
        public override void SetDefaults()
        {
            
            base.SetDefaults();
            
            Item.knockBack = 0.1f;
            Item.DamageType = DamageClass.Melee/* tModPorter Suggestion: Consider MeleeNoSpeed for no attack speed scaling */;
            Item.crit = 16;
            Item.rare = 2;
            Item.shootSpeed = 10;
            Item.value = Item.sellPrice(0, 0, 50, 0);
            Item.UseSound = SoundID.Item1;
            Item.noMelee = true;
            Item.useStyle = 5;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.scale = 1f;



            //item.shoot = ModContent.ProjectileType<Projectiles.TimeTrajectory>();
        }

        public override bool AltFunctionUse(Player player)
        {
            
            return true;
            
        }
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.useStyle = 1;
                Item.scale = 0.001f;
                Item.useTime = 30;
                Item.useAnimation = 30;
                Item.autoReuse = false;
                Item.damage = 32;
                Item.shoot = ModContent.ProjectileType<Projectiles.CardP2>();
            }
            else {
                Item.useStyle = 5;
                Item.scale = 1f;
                Item.useTime = 15;
                Item.useAnimation = 15;
                Item.autoReuse = true;
                Item.damage = 21;
                Item.shoot = ModContent.ProjectileType<Projectiles.CardP>();
            }
            return base.CanUseItem(player);
            
        }
        public override void AddRecipes()
        {
            base.AddRecipes();
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(150, 200);
            recipe.AddIngredient(55, 1);
            recipe.AddIngredient(154, 10);
            recipe.AddTile(18);
            recipe.Register();

        }
    }
}

