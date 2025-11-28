using System.Collections;
using UnityEngine;
using MagicTailor.Data;
using MagicTailor.Systems;
using MagicTailor.UI;

namespace MagicTailor
{
    /// <summary>
    /// 游戏主控制器 - 管理整个游戏流程
    /// </summary>
    public class GameController : MonoBehaviour
    {
        [Header("配置")]
        public GameConfig gameConfig;
        
        [Header("系统引用")]
        public UIManager uiManager;
        public CardManager cardManager;
        public AIImageGenerator aiGenerator;
        public ScoreSystem scoreSystem;
        
        [Header("游戏状态")]
        public int playerGold = 500;            // 玩家金币
        public int currentCustomerIndex = 0;    // 当前顾客索引
        
        private NPCRequest currentRequest;      // 当前NPC请求
        private GameState currentState;         // 当前游戏状态
        
        public enum GameState
        {
            WaitingForCustomer,     // 等待顾客
            ShowingRequest,         // 显示需求
            PlayerCrafting,         // 玩家制作
            Generating,             // AI生成中
            ShowingResult,          // 显示结果
            GameOver                // 游戏结束
        }
        
        void Start()
        {
            // 初始化系统
            InitializeSystems();
            
            // 开始第一位顾客
            StartNewCustomer();
        }
        
        /// <summary>
        /// 初始化各个系统
        /// </summary>
        void InitializeSystems()
        {
            // 绑定AI生成器事件
            if (aiGenerator != null)
            {
                aiGenerator.OnImageGenerated += OnImageGenerated;
                aiGenerator.OnGenerationFailed += OnGenerationFailed;
            }
            
            // 初始化UI
            if (uiManager != null)
            {
                uiManager.UpdateGoldDisplay(playerGold);
            }
            
            // 设置初始状态
            currentState = GameState.WaitingForCustomer;
        }
        
        /// <summary>
        /// 开始新顾客
        /// </summary>
        void StartNewCustomer()
        {
            if (gameConfig == null || gameConfig.npcRequests.Count == 0)
            {
                Debug.LogError("没有可用的NPC请求数据！");
                return;
            }
            
            // 循环选择NPC请求
            currentCustomerIndex = currentCustomerIndex % gameConfig.npcRequests.Count;
            currentRequest = gameConfig.npcRequests[currentCustomerIndex];
            
            // 更新UI显示
            uiManager.UpdateNPCDialogue(currentRequest);
            
            // 重置卡牌状态
            cardManager.ResetHand();
            
            // 设置状态
            currentState = GameState.PlayerCrafting;
            
            Debug.Log($"新顾客: {currentRequest.npcName} - {currentRequest.requestText}");
        }
        
        /// <summary>
        /// 开始生成服装
        /// </summary>
        public void StartGeneration()
        {
            if (currentState != GameState.PlayerCrafting)
            {
                Debug.Log("当前状态不允许生成");
                return;
            }
            
            if (!cardManager.CanStartCrafting())
            {
                Debug.Log("卡牌数量不足，无法开始合成");
                return;
            }
            
            // 获取选择的卡牌
            CardData[] selectedCards = cardManager.GetCraftingCards();
            
            if (selectedCards.Length == 0)
            {
                Debug.Log("没有选择任何卡牌");
                return;
            }
            
            // 设置生成状态
            currentState = GameState.Generating;
            uiManager.SetLoadingState(true);
            
            // 开始AI生成
            aiGenerator.GenerateClothingImage(selectedCards);
            
            Debug.Log($"开始生成，使用了 {selectedCards.Length} 张卡牌");
        }
        
        /// <summary>
        /// AI图像生成成功回调
        /// </summary>
        void OnImageGenerated(Texture2D generatedImage)
        {
            Debug.Log("图像生成成功");
            
            // 显示生成的图像
            uiManager.DisplayGeneratedImage(generatedImage);
            uiManager.SetLoadingState(false);
            
            // 计算分数和奖励
            StartCoroutine(EvaluateResult());
        }
        
        /// <summary>
        /// AI图像生成失败回调
        /// </summary>
        void OnGenerationFailed(string error)
        {
            Debug.LogError($"图像生成失败: {error}");
            
            uiManager.SetLoadingState(false);
            
            // 显示错误信息
            string errorMessage = "生成失败，请重试。\n错误信息: " + error;
            uiManager.ShowResult(errorMessage, 0);
            
            currentState = GameState.ShowingResult;
        }
        
        /// <summary>
        /// 评估结果
        /// </summary>
        IEnumerator EvaluateResult()
        {
            currentState = GameState.ShowingResult;
            
            // 获取选择的卡牌
            CardData[] selectedCards = cardManager.GetCraftingCards();
            
            // 计算匹配分数
            float matchScore = currentRequest.CalculateMatchScore(selectedCards);
            
            // 计算奖励
            int earnedGold = scoreSystem.CalculateReward(currentRequest, matchScore);
            
            // 更新玩家金币
            playerGold += earnedGold;
            uiManager.UpdateGoldDisplay(playerGold);
            uiManager.UpdateScoreDisplay(matchScore);
            
            // 生成AI评价（模拟）
            string aiComment = GenerateAIComment(matchScore, selectedCards);
            
            // 显示结果
            string resultMessage = $"{currentRequest.npcName}的评价:\n\n{aiComment}\n\n匹配度: {matchScore:P0}";
            uiManager.ShowResult(resultMessage, earnedGold);
            
            Debug.Log($"评估完成 - 匹配度: {matchScore:P0}, 奖励: {earnedGold} 金币");
            
            yield return null;
        }
        
        /// <summary>
        /// 生成AI评价（简化版本）
        /// </summary>
        string GenerateAIComment(float score, CardData[] cards)
        {
            string[] cardNames = new string[cards.Length];
            for (int i = 0; i < cards.Length; i++)
            {
                cardNames[i] = cards[i].cardName;
            }
            string cardList = string.Join("、", cardNames);
            
            if (score >= 0.8f)
            {
                return $"太完美了！你选择的{cardList}完全符合我的要求，这正是我想要的！";
            }
            else if (score >= 0.6f)
            {
                return $"不错！{cardList}的搭配很有创意，基本符合我的需求。";
            }
            else if (score >= 0.4f)
            {
                return $"嗯...{cardList}的组合还可以，但感觉还差点什么。";
            }
            else
            {
                return $"这个{cardList}的搭配...好像不太符合我的要求呢。";
            }
        }
        
        /// <summary>
        /// 下一位顾客
        /// </summary>
        public void NextCustomer()
        {
            if (currentState != GameState.ShowingResult)
            {
                return;
            }
            
            // 清空合成区
            cardManager.ClearCraftingArea();
            
            // 下一位顾客
            currentCustomerIndex++;
            
            // 开始新顾客
            StartNewCustomer();
        }
        
        /// <summary>
        /// 重新开始游戏
        /// </summary>
        public void RestartGame()
        {
            playerGold = 500;
            currentCustomerIndex = 0;
            
            uiManager.UpdateGoldDisplay(playerGold);
            uiManager.HideResult();
            
            StartNewCustomer();
        }
        
        /// <summary>
        /// 获取当前游戏状态
        /// </summary>
        public GameState GetCurrentState()
        {
            return currentState;
        }
        
        /// <summary>
        /// 获取当前NPC请求
        /// </summary>
        public NPCRequest GetCurrentRequest()
        {
            return currentRequest;
        }
        
        void OnDestroy()
        {
            // 解绑事件
            if (aiGenerator != null)
            {
                aiGenerator.OnImageGenerated -= OnImageGenerated;
                aiGenerator.OnGenerationFailed -= OnGenerationFailed;
            }
        }
    }
}