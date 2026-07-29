using Terraria;
using Terraria.ModLoader;

namespace 灼镜.Buff
{
    public class horn : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = false;
            Main.debuff[Type] = false;
            Main.buffNoTimeDisplay[Type] = false;
            
            // 设置Buff显示名称和描述
            DisplayName.SetDefault("鼓舞");
            Description.SetDefault("增加50%所有伤害，30%近战攻速，20%生命恢复\n濒死时恢复满血");
        }
        
        // 冷却时间计数器（以帧为单位）
        private int cooldownTimer = 0;
        
        public override void Update(Player player, ref int buffIndex)
        {
            // 减少冷却时间
            if (cooldownTimer > 0)
                cooldownTimer--;
            
            // 常驻增益效果
            player.GetDamage(DamageClass.Generic) += 0.5f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.3f;
            player.lifeRegen += 100;
            
            // 濒死恢复效果（有5秒冷却时间）
            if (player.statLife < player.statLifeMax * 0.2f && cooldownTimer <= 0)
            {
                player.statLife = player.statLifeMax; // 恢复满血
                cooldownTimer = 300; // 5秒冷却（60帧/秒 × 5秒 = 300帧）
            }
        }
        
        // 可选的：修改Buff提示信息
        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            if (cooldownTimer > 0)
            {
                int seconds = cooldownTimer / 60;
                tip += $"\n[濒死恢复冷却中: {seconds}秒]";
            }
            else
            {
                tip += "\n[濒死恢复效果可用]";
            }
        }
    }
}