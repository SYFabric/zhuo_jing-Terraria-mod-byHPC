using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;

namespace 灼镜.Buff
{
    public class slow : ModBuff
    {
        // Compatibility stubs for older tModLoader-ported code
        public bool canBeCleared = false;
        public bool longerExpertDebuff = false;
        public bool CanBeCleared { get => canBeCleared; set => canBeCleared = value; }
        public bool LongerExpertDebuff { get => longerExpertDebuff; set => longerExpertDebuff = value; }

        int n1 = 0;
        Vector2 v1=new Vector2(0f,0f);
        Vector2 v2 = new Vector2(0f, 0f);
        public override void Update(NPC npc, ref int buffIndex)
        {
            base.Update(npc, ref buffIndex);

            if (npc.boss != true) {
                npc.velocity.X = npc.velocity.X * 0.1f;
                npc.velocity.Y = npc.velocity.Y * 0.1f;
            }
              
          
           
           /* if (npc.type == ModContent.NPCType<NPCs.Slime.animalSlime>()) {

                npc.velocity -= new Microsoft.Xna.Framework.Vector2(npc.velocity.X *= 0.80f, npc.velocity.Y *= 0.80f);

            }*/
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // DisplayName.SetDefault("龙痰");
            // Description.SetDefault("龙王的痰陷住了你");
            
            Main.buffNoSave[Type] = true;
         
            Main.debuff[Type] = false;
        
            this.canBeCleared/* tModPorter Note: Removed. Use BuffID.Sets.NurseCannotRemoveDebuff instead, and invert the logic */ = false;
            
            Main.lightPet[Type] = false;
         
            Main.buffNoTimeDisplay[Type] = false;
           
            this.longerExpertDebuff/* tModPorter Note: Removed. Use BuffID.Sets.LongerExpertDebuff instead */ = false;
        
            Main.pvpBuff[Type] = true;
           
            Main.vanityPet[Type] = false;
        }

    }
}
