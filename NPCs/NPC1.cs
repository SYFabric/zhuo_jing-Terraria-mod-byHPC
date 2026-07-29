using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace 灼镜.NPCs
{
    class NPC1:ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
        {
            return true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            
            NPC.lifeMax = 150;
            NPC.damage = 21;
            NPC.defDefense = 5;
            NPC.width = 30;
            NPC.height = 25;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.friendly = false;
            AnimationType = NPCID.BlueSlime;
            AIType = NPCID.BlueSlime;
            NPC.aiStyle = NPCID.BlueSlime;
            
            




        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return SpawnCondition.OverworldDaySlime.Chance * 0.5f;

        }
        public override void OnKill()
        {
            base.OnKill();
            if (Terraria.Main.rand.Next() == 0)
            {
                 Terraria.Item.NewItem(NPC.GetSource_Loot(), (int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height, ItemID.Gel);
            }
            if (Terraria.Main.rand.Next(30) == 0)
            {
                 Terraria.Item.NewItem(NPC.GetSource_Loot(), (int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height, ItemID.GoldCoin,2);
            }



        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            
            Terraria.Main.npcFrameCount[NPC.type] = 2;
            // // DisplayName.SetDefault("野兽史莱姆");
            NPCID.Sets.DangerDetectRange[NPC.type] = 1000;

        }
        public override void AI()
        {
            base.AI();
            if (NPC.life <= NPC.lifeMax) { 
            
            
            
            
            
            }
        }







    }

    }



    

