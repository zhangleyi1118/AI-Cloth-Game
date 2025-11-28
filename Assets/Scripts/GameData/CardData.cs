using System;
using UnityEngine;

namespace MagicTailor.Data
{
    /// <summary>
    /// 卡牌数据结构
    /// </summary>
    [Serializable]
    public class CardData
    {
        [Header("基础信息")]
        public string cardName;         // 卡牌名称，如"红色丝绸"
        public string description;      // 卡牌描述
        public Sprite cardIcon;         // 卡牌图标
        
        [Header("标签属性")]
        public string[] tags;           // 对应的标签，如["Red", "Silk", "Noble"]
        
        [Header("稀有度")]
        public CardRarity rarity = CardRarity.Common;
        
        [Header("AI提示词")]
        public string promptKeyword;    // 用于AI生成的关键词
        
        public CardData(string name, string[] cardTags, string prompt = "")
        {
            cardName = name;
            tags = cardTags;
            promptKeyword = string.IsNullOrEmpty(prompt) ? name : prompt;
        }
    }
    
    public enum CardRarity
    {
        Common,     // 普通
        Rare,       // 稀有
        Epic,       // 史诗
        Legendary   // 传说
    }
}