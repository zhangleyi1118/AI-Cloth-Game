using UnityEngine;
using MagicTailor.Data;

namespace MagicTailor.Systems
{
    /// <summary>
    /// 评分系统 - 计算玩家表现和奖励
    /// </summary>
    public class ScoreSystem : MonoBehaviour
    {
        [Header("评分设置")]
        public AnimationCurve rewardCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        public float perfectScoreMultiplier = 2f;       // 完美分数倍数
        public float goodScoreThreshold = 0.8f;         // 优秀分数阈值
        public float averageScoreThreshold = 0.6f;      // 平均分数阈值
        
        [Header("奖励设置")]
        public int minReward = 50;                      // 最小奖励
        public int maxReward = 300;                     // 最大奖励
        public int perfectBonus = 100;                  // 完美奖励加成
        
        /// <summary>
        /// 计算奖励金币
        /// </summary>
        public int CalculateReward(NPCRequest request, float matchScore)
        {
            if (request == null)
            {
                return minReward;
            }
            
            // 基础奖励
            int baseReward = request.baseReward;
            
            // 根据匹配度计算奖励倍数
            float rewardMultiplier = rewardCurve.Evaluate(matchScore);
            
            // 计算最终奖励
            int finalReward = Mathf.RoundToInt(baseReward * rewardMultiplier);
            
            // 完美分数额外奖励
            if (matchScore >= 1f)
            {
                finalReward += perfectBonus;
            }
            
            // 限制奖励范围
            finalReward = Mathf.Clamp(finalReward, minReward, maxReward);
            
            return finalReward;
        }
        
        /// <summary>
        /// 获取评价等级
        /// </summary>
        public ScoreGrade GetScoreGrade(float matchScore)
        {
            if (matchScore >= 1f)
            {
                return ScoreGrade.Perfect;
            }
            else if (matchScore >= goodScoreThreshold)
            {
                return ScoreGrade.Excellent;
            }
            else if (matchScore >= averageScoreThreshold)
            {
                return ScoreGrade.Good;
            }
            else if (matchScore >= 0.3f)
            {
                return ScoreGrade.Average;
            }
            else
            {
                return ScoreGrade.Poor;
            }
        }
        
        /// <summary>
        /// 获取评价文本
        /// </summary>
        public string GetGradeText(ScoreGrade grade)
        {
            switch (grade)
            {
                case ScoreGrade.Perfect:
                    return "完美！";
                case ScoreGrade.Excellent:
                    return "优秀！";
                case ScoreGrade.Good:
                    return "良好";
                case ScoreGrade.Average:
                    return "一般";
                case ScoreGrade.Poor:
                    return "需要改进";
                default:
                    return "未知";
            }
        }
        
        /// <summary>
        /// 获取评价颜色
        /// </summary>
        public Color GetGradeColor(ScoreGrade grade)
        {
            switch (grade)
            {
                case ScoreGrade.Perfect:
                    return new Color(1f, 0.8f, 0f, 1f);        // 金色
                case ScoreGrade.Excellent:
                    return new Color(0.2f, 1f, 0.2f, 1f);      // 绿色
                case ScoreGrade.Good:
                    return new Color(0.2f, 0.8f, 1f, 1f);      // 蓝色
                case ScoreGrade.Average:
                    return new Color(1f, 0.8f, 0.2f, 1f);      // 橙色
                case ScoreGrade.Poor:
                    return new Color(1f, 0.3f, 0.3f, 1f);      // 红色
                default:
                    return Color.white;
            }
        }
        
        void Start()
        {
            // 初始化默认奖励曲线
            if (rewardCurve.keys.Length == 0)
            {
                rewardCurve = new AnimationCurve(
                    new Keyframe(0f, 0.3f),     // 0分时给30%奖励
                    new Keyframe(0.5f, 0.7f),   // 50分时给70%奖励
                    new Keyframe(1f, 1.5f)      // 100分时给150%奖励
                );
            }
        }
    }
    
    /// <summary>
    /// 评价等级枚举
    /// </summary>
    public enum ScoreGrade
    {
        Poor,       // 差
        Average,    // 一般
        Good,       // 良好
        Excellent,  // 优秀
        Perfect     // 完美
    }
}