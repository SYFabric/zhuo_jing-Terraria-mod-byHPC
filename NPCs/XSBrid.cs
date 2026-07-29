using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Terraria.GameContent;

namespace 灼镜.NPCs
{
    [AutoloadHead]
    class XSBrid : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod)
        {
            return true;
        }

        public override void SetStaticDefaults()
        {
            // // DisplayName.SetDefault("学神鸽鸽");
            Main.npcFrameCount[NPC.type] = 26;
            NPCID.Sets.ExtraFramesCount[NPC.type] = 7;
            NPCID.Sets.AttackFrameCount[NPC.type] = NPCID.Sets.AttackFrameCount[NPCID.Merchant];
            NPCID.Sets.DangerDetectRange[NPC.type] = 1000;
            NPCID.Sets.AttackType[NPC.type] = 0;
            NPCID.Sets.AttackTime[NPC.type] = 240;
            NPCID.Sets.AttackAverageChance[NPC.type] = 5;

            // 添加这些集合以确保城镇NPC正常工作
            NPCID.Sets.HatOffsetY[NPC.type] = 4;
            NPCID.Sets.NoTownNPCHappiness[NPC.type] = false;
            NPCID.Sets.NeedsExpertScaling[NPC.type] = false;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 22;
            NPC.height = 32;
            NPC.aiStyle = 7;  // 城镇NPC的AI风格
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Merchant;

            // 添加这些属性以确保NPC能正确运行
            NPC.rarity = 1;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            // 修复：检查玩家是否有足够的金钱
            bool hasEnoughMoney = false;

            // 检查所有玩家是否拥有至少1银币
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active)
                {
                    // 检查玩家库存中的金钱总额
                    int playerMoney = 0;
                    for (int j = 0; j < player.inventory.Length; j++)
                    {
                        Item item = player.inventory[j];
                        if (item.type == ItemID.CopperCoin)
                            playerMoney += item.stack;
                        else if (item.type == ItemID.SilverCoin)
                            playerMoney += item.stack * 100;
                        else if (item.type == ItemID.GoldCoin)
                            playerMoney += item.stack * 10000;
                        else if (item.type == ItemID.PlatinumCoin)
                            playerMoney += item.stack * 1000000;
                    }

                    if (playerMoney >= 100)  // 1银币 = 100铜币
                    {
                        hasEnoughMoney = true;
                        break;
                    }
                }
            }

            // 条件：已有3个城镇NPC，玩家有至少1银币，且击败了克苏鲁之眼
            return numTownNPCs >= 3 && hasEnoughMoney && NPC.downedBoss1;
        }

        public override List<string> SetNPCNameList()
        {
            // 修复：应该返回一个名字列表，而不是单个名字
            return new List<string> { "学神", "学神君", "小学神" };
        }

        public override string GetChat()
        {
            Terraria.Utilities.WeightedRandom<string> chat = new Terraria.Utilities.WeightedRandom<string>();

            // 添加普通对话
            chat.Add("我只是个鸽子啊，你为什么要迫害我");
            chat.Add("你去挑战三大古神不好吗，我只是个画贴图的而已");
            chat.Add("让我清净清净吧");
            chat.Add("别给自己找麻烦了，我自认打不过你");
            chat.Add("你不会从我这得到任何好处的");

            // 日食时
            if (Main.eclipse)
            {
                chat.Add("可以帮忙写作业吗", 2.0);  // 更高的权重
            }

            // 血月时
            if (Main.bloodMoon)
            {
                chat.Add("可以帮忙写作业吗", 2.0);  // 更高的权重
            }

            return chat.Get();  // 从WeightedRandom中获取一个随机对话
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = "诅咒";  // 修复：直接使用字符串，或如果需要翻译
            // 或者使用：button = Language.GetTextValue("LegacyInterface.28"); // 原版的"商店"文本
            button2 = "";  // 不需要第二个按钮
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shop)
        {
            if (firstButton)
            {
                // 当点击第一个按钮时的逻辑
                // 你可以在这里打开商店或其他功能
                // shop = "YourShopName";  // 如果你有商店
            }
        }
    }
}