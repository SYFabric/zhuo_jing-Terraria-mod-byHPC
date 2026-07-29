

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
namespace 灼镜.Buff
{
    class buff1:ModBuff
    {
        // Compatibility stubs for older tModLoader-ported code
        // Some ports referenced these fields/properties directly; add both
        // lowercase fields and PascalCase properties to satisfy callers.
        public bool canBeCleared = false;
        public bool longerExpertDebuff = false;
        public bool CanBeCleared { get => canBeCleared; set => canBeCleared = value; }
        public bool LongerExpertDebuff { get => longerExpertDebuff; set => longerExpertDebuff = value; }

        public override void Update(Terraria.NPC npc, ref int buffIndex)
        {
            base.Update(npc, ref buffIndex);
            Lighting.AddLight(npc.Center, 252, 235, 0);
            if (npc.lifeRegen > 0)
            {
                npc.lifeRegen = 0;


            }
            npc.lifeRegen -= 1000;
            
            

        }
        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);
            Lighting.AddLight(player.Center, 0, 1.0f, 0f);
            if (player.lifeRegen > 0) {
                player.lifeRegen = 0;
            
            
            }
            player.lifeRegenTime = 0;
            player.lifeRegen -= 2000;
            
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("圣剑洗礼");
            // Description.SetDefault("你被圣光笼罩，每秒将流逝40血");
            Main.buffNoSave[Type] = true;
            Main.debuff[Type]=true;
            this.canBeCleared/* tModPorter Note: Removed. Use BuffID.Sets.NurseCannotRemoveDebuff instead, and invert the logic */ = true;
            Main.lightPet[Type] = false;
            Main.buffNoTimeDisplay[Type] = false;
            this.longerExpertDebuff/* tModPorter Note: Removed. Use BuffID.Sets.LongerExpertDebuff instead */ = false;
            Main.pvpBuff[Type] = true;
            Main.vanityPet[Type] = false;
            










        }





    }
}
