using System;
using UnityEngine;

namespace MagicTailor.Data
{
    /// <summary>
    /// NPC请求数据结构
    /// </summary>
    [Serializable]
    public class NPCRequest
    {
        [Header("NPC信息")]
        public string npcName;          // NPC名字
        public Sprite npcAvatar;        // NPC头像
        
        [Header("请求内容")]
        public string requestText;      // 显示给玩家的需求文本
        public string[] hiddenTags;    // 隐藏的标签要求，用于评分
        
        [Header("评分权重")]
        public float[] tagWeights;      // 每个标签的权重
        
        [Header("奖励")]
        public int baseReward = 100;    // 基础奖励金币
        
        public NPCRequest(string name, string request, string[] tags, float[] weights = null)
        {
            npcName = name;
            requestText = request;
            hiddenTags = tags;
            tagWeights = weights ?? new float[tags.Length];
            
            // 如果没有指定权重，默认平均分配
            if (weights == null)
            {
                for (int i = 0; i < tagWeights.Length; i++)
                {
                    tagWeights[i] = 1f / tags.Length;
                }
            }
        }
        
        /// <summary>
        /// 计算玩家选择的卡牌与需求的匹配度
        /// </summary>
        public float CalculateMatchScore(CardData[] selectedCards)
        {
            float totalScore = 0f;
            
            for (int i = 0; i < hiddenTags.Length; i++)
            {
                string requiredTag = hiddenTags[i];
                bool tagFound = false;
                
                foreach (var card in selectedCards)
                {
                    foreach (var cardTag in card.tags)
                    {
                        if (cardTag.Equals(requiredTag, StringComparison.OrdinalIgnoreCase))
                        {
                            tagFound = true;
                            break;
                        }
                    }
                    if (tagFound) break;
                }
                
                if (tagFound)
                {
                    totalScore += tagWeights[i];
                }
            }
            
            return Mathf.Clamp01(totalScore);
        }
    }
}