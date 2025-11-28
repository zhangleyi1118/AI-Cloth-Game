using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using MagicTailor.Data;
using MagicTailor.Systems;

namespace MagicTailor.UI
{
    /// <summary>
    /// 卡牌UI组件 - 处理单张卡牌的显示和交互
    /// </summary>
    public class CardUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("UI组件")]
        public TextMeshProUGUI cardNameText;    // 卡牌名称文本
        public Image cardBackground;            // 卡牌背景
        public Image cardIcon;                  // 卡牌图标
        
        [Header("拖拽设置")]
        public Canvas canvas;                   // 用于拖拽时的层级控制
        
        private CardData cardData;
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Vector3 originalPosition;
        private Transform originalParent;
        private CardManager cardManager;
        private bool isDragging = false;
        
        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            if (canvas == null)
            {
                canvas = GetComponentInParent<Canvas>();
            }
        }
        
        void Start()
        {
            cardManager = FindObjectOfType<CardManager>();
        }
        
        /// <summary>
        /// 初始化卡牌数据
        /// </summary>
        public void Initialize(CardData data)
        {
            cardData = data;
            UpdateDisplay();
        }
        
        /// <summary>
        /// 更新卡牌显示
        /// </summary>
        void UpdateDisplay()
        {
            if (cardData == null) return;
            
            cardNameText.text = cardData.cardName;
            
            // 根据稀有度设置背景颜色
            Color backgroundColor = GetRarityColor(cardData.rarity);
            cardBackground.color = backgroundColor;
            
            // 设置图标
            if (cardData.cardIcon != null)
            {
                cardIcon.sprite = cardData.cardIcon;
                cardIcon.gameObject.SetActive(true);
            }
            else
            {
                cardIcon.gameObject.SetActive(false);
            }
        }
        
        /// <summary>
        /// 根据稀有度获取颜色
        /// </summary>
        Color GetRarityColor(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Common:
                    return new Color(0.8f, 0.8f, 0.8f, 1f);    // 灰色
                case CardRarity.Rare:
                    return new Color(0.3f, 0.7f, 1f, 1f);      // 蓝色
                case CardRarity.Epic:
                    return new Color(0.8f, 0.3f, 1f, 1f);      // 紫色
                case CardRarity.Legendary:
                    return new Color(1f, 0.6f, 0.2f, 1f);      // 橙色
                default:
                    return Color.white;
            }
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            originalPosition = rectTransform.anchoredPosition;
            originalParent = transform.parent;
            
            // 设置为半透明
            canvasGroup.alpha = 0.6f;
            canvasGroup.blocksRaycasts = false;
            
            // 移动到Canvas最前面以确保在最上层
            transform.SetParent(canvas.transform);
            transform.SetAsLastSibling();
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;
            
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            
            // 检查是否拖拽到合成槽
            bool droppedInSlot = false;
            
            // 使用射线检测找到拖拽目标
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            foreach (var result in results)
            {
                var craftingSlot = result.gameObject.GetComponent<CraftingSlot>();
                if (craftingSlot != null && craftingSlot.IsEmpty())
                {
                    // 放入合成槽
                    craftingSlot.SetCard(this);
                    droppedInSlot = true;
                    break;
                }
            }
            
            if (!droppedInSlot)
            {
                // 返回原位置
                ReturnToOriginalPosition();
            }
        }
        
        /// <summary>
        /// 返回原始位置
        /// </summary>
        public void ReturnToOriginalPosition()
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = originalPosition;
        }
        
        /// <summary>
        /// 获取卡牌数据
        /// </summary>
        public CardData GetCardData()
        {
            return cardData;
        }
        
        /// <summary>
        /// 设置卡牌是否可交互
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            canvasGroup.interactable = interactable;
            canvasGroup.alpha = interactable ? 1f : 0.5f;
        }
    }
}