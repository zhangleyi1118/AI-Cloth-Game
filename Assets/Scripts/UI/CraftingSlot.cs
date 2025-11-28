using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MagicTailor.Systems;

namespace MagicTailor.UI
{
    /// <summary>
    /// 合成槽 - 用于放置卡牌进行合成
    /// </summary>
    public class CraftingSlot : MonoBehaviour, IDropHandler
    {
        [Header("UI组件")]
        public Image slotBackground;            // 槽位背景
        public Button removeButton;             // 移除按钮
        
        [Header("视觉效果")]
        public Color emptyColor = Color.gray;   // 空槽颜色
        public Color filledColor = Color.white; // 有卡牌时的颜色
        
        private CardUI currentCard;
        private CardManager cardManager;
        
        void Start()
        {
            cardManager = FindObjectOfType<CardManager>();
            
            // 绑定移除按钮事件
            if (removeButton != null)
            {
                removeButton.onClick.AddListener(RemoveCard);
                removeButton.gameObject.SetActive(false);
            }
            
            UpdateVisuals();
        }
        
        public void OnDrop(PointerEventData eventData)
        {
            var cardUI = eventData.pointerDrag?.GetComponent<CardUI>();
            if (cardUI != null && IsEmpty())
            {
                SetCard(cardUI);
            }
        }
        
        /// <summary>
        /// 设置卡牌到槽位
        /// </summary>
        public void SetCard(CardUI card)
        {
            if (currentCard != null) return; // 槽位已占用
            
            currentCard = card;
            
            // 将卡牌移动到槽位
            card.transform.SetParent(transform);
            card.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            
            // 通知卡牌管理器
            cardManager?.OnCardPlacedInSlot(card, this);
            
            UpdateVisuals();
        }
        
        /// <summary>
        /// 移除卡牌
        /// </summary>
        public void RemoveCard()
        {
            if (currentCard == null) return;
            
            var card = currentCard;
            currentCard = null;
            
            // 将卡牌返回手牌区
            card.ReturnToOriginalPosition();
            
            // 通知卡牌管理器
            cardManager?.OnCardRemovedFromSlot(card, this);
            
            UpdateVisuals();
        }
        
        /// <summary>
        /// 检查槽位是否为空
        /// </summary>
        public bool IsEmpty()
        {
            return currentCard == null;
        }
        
        /// <summary>
        /// 获取当前卡牌
        /// </summary>
        public CardUI GetCurrentCard()
        {
            return currentCard;
        }
        
        /// <summary>
        /// 更新视觉效果
        /// </summary>
        void UpdateVisuals()
        {
            if (slotBackground != null)
            {
                slotBackground.color = IsEmpty() ? emptyColor : filledColor;
            }
            
            if (removeButton != null)
            {
                removeButton.gameObject.SetActive(!IsEmpty());
            }
        }
        
        /// <summary>
        /// 清空槽位（用于重置游戏状态）
        /// </summary>
        public void Clear()
        {
            if (currentCard != null)
            {
                currentCard.ReturnToOriginalPosition();
                currentCard = null;
                UpdateVisuals();
            }
        }
    }
}