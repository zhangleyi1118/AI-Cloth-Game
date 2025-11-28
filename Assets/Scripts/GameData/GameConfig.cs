using System.Collections.Generic;
using UnityEngine;

namespace MagicTailor.Data
{
    /// <summary>
    /// 游戏配置数据
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Magic Tailor/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("卡牌库")]
        public List<CardData> allCards = new List<CardData>();
        
        [Header("NPC请求库")]
        public List<NPCRequest> npcRequests = new List<NPCRequest>();
        
        [Header("游戏设置")]
        public int startingHandSize = 7;        // 起始手牌数量
        public int maxCraftingSlots = 5;        // 最大合成槽数量
        public int minCraftingCards = 3;        // 最少需要的合成卡牌数
        
        [Header("AI设置")]
        public string aiApiUrl = "your-ai-api-endpoint";
        public string aiApiKey = "your-api-key";
        
        [Header("美术资源")]
        public Sprite baseBodySprite;           // 基础人体图
        public Texture2D maskTexture;           // 遮罩图
        public Sprite backgroundSprite;         // 背景图
        
        void OnValidate()
        {
            // 初始化默认卡牌数据
            if (allCards.Count == 0)
            {
                InitializeDefaultCards();
            }
            
            // 初始化默认NPC请求
            if (npcRequests.Count == 0)
            {
                InitializeDefaultRequests();
            }
        }
        
        void InitializeDefaultCards()
        {
            allCards.AddRange(new CardData[]
            {
                // 颜色系列
                new CardData("红色", new string[] {"Red", "Passionate", "Dangerous"}, "red color"),
                new CardData("黑色", new string[] {"Black", "Mysterious", "Elegant"}, "black color"),
                new CardData("白色", new string[] {"White", "Pure", "Noble"}, "white color"),
                new CardData("金色", new string[] {"Gold", "Luxury", "Noble"}, "golden color"),
                
                // 材质系列
                new CardData("丝绸", new string[] {"Silk", "Smooth", "Noble"}, "silk fabric"),
                new CardData("皮革", new string[] {"Leather", "Tough", "Dangerous"}, "leather material"),
                new CardData("蕾丝", new string[] {"Lace", "Delicate", "Romantic"}, "lace fabric"),
                new CardData("金属", new string[] {"Metal", "Hard", "Futuristic"}, "metallic material"),
                
                // 风格系列
                new CardData("铠甲", new string[] {"Armor", "Protection", "Dangerous"}, "armor style"),
                new CardData("长裙", new string[] {"Dress", "Elegant", "Romantic"}, "long dress"),
                new CardData("短裙", new string[] {"Skirt", "Cute", "Youthful"}, "short skirt"),
                new CardData("西装", new string[] {"Suit", "Professional", "Noble"}, "business suit"),
                
                // 装饰系列
                new CardData("花朵", new string[] {"Flower", "Beautiful", "Romantic"}, "flower decoration"),
                new CardData("宝石", new string[] {"Gem", "Sparkle", "Luxury"}, "gemstone decoration"),
                new CardData("羽毛", new string[] {"Feather", "Light", "Elegant"}, "feather decoration"),
                new CardData("刺绣", new string[] {"Embroidery", "Detailed", "Noble"}, "embroidered pattern")
            });
        }
        
        void InitializeDefaultRequests()
        {
            npcRequests.AddRange(new NPCRequest[]
            {
                new NPCRequest(
                    "艾莉丝", 
                    "我今晚要去参加前男友的婚礼，我要穿得高贵但又有杀气。",
                    new string[] {"Noble", "Dangerous"},
                    new float[] {0.5f, 0.5f}
                ),
                new NPCRequest(
                    "莉莉", 
                    "我想要一件浪漫的衣服去约会，最好是粉色系的。",
                    new string[] {"Romantic", "Cute"},
                    new float[] {0.6f, 0.4f}
                ),
                new NPCRequest(
                    "维多利亚", 
                    "我需要一套专业的商务装，要显得有权威感。",
                    new string[] {"Professional", "Noble"},
                    new float[] {0.7f, 0.3f}
                ),
                new NPCRequest(
                    "露娜", 
                    "我要参加一个神秘的夜晚聚会，需要神秘而优雅的装扮。",
                    new string[] {"Mysterious", "Elegant"},
                    new float[] {0.5f, 0.5f}
                )
            });
        }
    }
}