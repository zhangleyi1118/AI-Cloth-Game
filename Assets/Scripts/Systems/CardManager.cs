using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MagicTailor.Data;
using MagicTailor.UI;

namespace MagicTailor.Systems
{
    /// <summary>
    /// 卡牌管理器 - 处理卡牌的生成、分发和管理
    /// </summary>
    public class CardManager : MonoBehaviour
    {
        [Header("配置")]
        public GameConfig gameConfig;
        
        [Header("UI引用")]
        public Transform handCardsParent;       // 手牌区域父对象
        public GameObject cardPrefab;           // 卡牌预制体
        public CraftingSlot[] craftingSlots;    // 合成槽数组
        
        [Header("卡牌设置")]
        public int maxHandSize = 10;            // 最大手牌数量
        
        private List<CardData> playerDeck = new List<CardData>();       // 玩家卡组
        private List<CardUI> handCards = new List<CardUI>();            // 当前手牌UI
        private List<CardUI> craftingCards = new List<CardUI>();        // 合成区卡牌
        
        private UIManager uiManager;
        
        void Start()
        {
            uiManager = FindObjectOfType<UIManager>();
            
            // 初始化玩家卡组
            InitializePlayerDeck();
            
            // 发放初始手牌
            DrawInitialHand();
        }
        
        /// <summary>
        /// 初始化玩家卡组
        /// </summary>
        void InitializePlayerDeck()
        {
            if (gameConfig == null || gameConfig.allCards.Count == 0)
            {
                Debug.LogError("GameConfig 或卡牌数据为空！");
                return;
            }
            
            // 复制所有可用卡牌到玩家卡组
            playerDeck.AddRange(gameConfig.allCards);
            
            // 打乱卡组
            ShuffleDeck();
        }
        
        /// <summary>
        /// 打乱卡组
        /// </summary>
        void ShuffleDeck()
        {
            for (int i = 0; i < playerDeck.Count; i++)
            {
                var temp = playerDeck[i];
                int randomIndex = Random.Range(i, playerDeck.Count);
                playerDeck[i] = playerDeck[randomIndex];
                playerDeck[randomIndex] = temp;
            }
        }
        
        /// <summary>
        /// 发放初始手牌
        /// </summary>
        void DrawInitialHand()
        {
            int handSize = Mathf.Min(gameConfig.startingHandSize, playerDeck.Count);
            
            for (int i = 0; i < handSize; i++)
            {
                DrawCard();
            }
        }
        
        /// <summary>
        /// 抽取一张卡牌
        /// </summary>
        public void DrawCard()
        {
            if (handCards.Count >= maxHandSize)
            {
                Debug.Log("手牌已满，无法抽取更多卡牌");
                return;
            }
            
            if (playerDeck.Count == 0)
            {
                Debug.Log("卡组为空，无法抽取卡牌");
                return;
            }
            
            // 从卡组顶部抽取卡牌
            CardData cardData = playerDeck[0];
            playerDeck.RemoveAt(0);
            
            // 创建卡牌UI
            CreateCardUI(cardData);
        }
        
        /// <summary>
        /// 创建卡牌UI
        /// </summary>
        void CreateCardUI(CardData cardData)
        {
            GameObject cardObject = Instantiate(cardPrefab, handCardsParent);
            CardUI cardUI = cardObject.GetComponent<CardUI>();
            
            if (cardUI != null)
            {
                cardUI.Initialize(cardData);
                handCards.Add(cardUI);
            }
            else
            {
                Debug.LogError("卡牌预制体缺少 CardUI 组件！");
            }
        }
        
        /// <summary>
        /// 当卡牌被放入合成槽时调用
        /// </summary>
        public void OnCardPlacedInSlot(CardUI card, CraftingSlot slot)
        {
            if (!craftingCards.Contains(card))
            {
                craftingCards.Add(card);
            }
            
            // 更新生成按钮状态
            UpdateGenerateButtonState();
        }
        
        /// <summary>
        /// 当卡牌从合成槽移除时调用
        /// </summary>
        public void OnCardRemovedFromSlot(CardUI card, CraftingSlot slot)
        {
            craftingCards.Remove(card);
            
            // 更新生成按钮状态
            UpdateGenerateButtonState();
        }
        
        /// <summary>
        /// 更新生成按钮状态
        /// </summary>
        void UpdateGenerateButtonState()
        {
            int selectedCount = craftingCards.Count;
            int minRequired = gameConfig.minCraftingCards;
            
            uiManager?.UpdateGenerateButtonState(selectedCount, minRequired);
        }
        
        /// <summary>
        /// 获取当前合成区的卡牌数据
        /// </summary>
        public CardData[] GetCraftingCards()
        {
            return craftingCards.Select(cardUI => cardUI.GetCardData()).ToArray();
        }
        
        /// <summary>
        /// 清空合成区
        /// </summary>
        public void ClearCraftingArea()
        {
            foreach (var slot in craftingSlots)
            {
                slot.Clear();
            }
            
            craftingCards.Clear();
            UpdateGenerateButtonState();
        }
        
        /// <summary>
        /// 重置手牌（新一轮游戏）
        /// </summary>
        public void ResetHand()
        {
            // 清空当前手牌
            foreach (var card in handCards)
            {
                if (card != null)
                {
                    Destroy(card.gameObject);
                }
            }
            handCards.Clear();
            
            // 清空合成区
            ClearCraftingArea();
            
            // 重新发放手牌
            DrawInitialHand();
        }
        
        /// <summary>
        /// 添加新卡牌到卡组（商店购买等）
        /// </summary>
        public void AddCardToDeck(CardData newCard)
        {
            playerDeck.Add(newCard);
        }
        
        /// <summary>
        /// 获取手牌数量
        /// </summary>
        public int GetHandCount()
        {
            return handCards.Count;
        }
        
        /// <summary>
        /// 获取合成区卡牌数量
        /// </summary>
        public int GetCraftingCount()
        {
            return craftingCards.Count;
        }
        
        /// <summary>
        /// 检查是否可以开始合成
        /// </summary>
        public bool CanStartCrafting()
        {
            return craftingCards.Count >= gameConfig.minCraftingCards;
        }
    }
}