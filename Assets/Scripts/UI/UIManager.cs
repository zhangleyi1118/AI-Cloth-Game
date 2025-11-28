using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicTailor.Data;

namespace MagicTailor.UI
{
    /// <summary>
    /// UI管理器 - 控制所有UI元素
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("主要UI区域")]
        public RawImage displayImage;           // 显示AI生成图片的区域
        public GameObject loadingSpinner;       // 加载动画
        
        [Header("对话区域")]
        public TextMeshProUGUI npcNameText;     // NPC名字
        public TextMeshProUGUI dialogueText;    // 对话内容
        public Image npcAvatarImage;            // NPC头像
        
        [Header("合成区域")]
        public Transform craftingSlotsParent;   // 合成槽父对象
        public Button generateButton;           // 生成按钮
        
        [Header("手牌区域")]
        public Transform handCardsParent;       // 手牌父对象
        public GameObject cardPrefab;           // 卡牌预制体
        
        [Header("游戏信息")]
        public TextMeshProUGUI goldText;        // 金币显示
        public TextMeshProUGUI scoreText;       // 分数显示
        
        [Header("结果面板")]
        public GameObject resultPanel;          // 结果面板
        public TextMeshProUGUI resultText;      // 结果文本
        public Button nextCustomerButton;       // 下一位顾客按钮
        
        private GameController gameController;
        
        void Start()
        {
            gameController = FindObjectOfType<GameController>();
            
            // 绑定按钮事件
            generateButton.onClick.AddListener(OnGenerateClicked);
            nextCustomerButton.onClick.AddListener(OnNextCustomerClicked);
            
            // 初始化UI状态
            SetLoadingState(false);
            resultPanel.SetActive(false);
        }
        
        /// <summary>
        /// 更新NPC对话显示
        /// </summary>
        public void UpdateNPCDialogue(NPCRequest request)
        {
            npcNameText.text = request.npcName;
            dialogueText.text = request.requestText;
            
            if (request.npcAvatar != null)
            {
                npcAvatarImage.sprite = request.npcAvatar;
            }
        }
        
        /// <summary>
        /// 更新金币显示
        /// </summary>
        public void UpdateGoldDisplay(int gold)
        {
            goldText.text = $"金币: {gold}";
        }
        
        /// <summary>
        /// 更新分数显示
        /// </summary>
        public void UpdateScoreDisplay(float score)
        {
            scoreText.text = $"匹配度: {score:P0}";
        }
        
        /// <summary>
        /// 设置加载状态
        /// </summary>
        public void SetLoadingState(bool isLoading)
        {
            loadingSpinner.SetActive(isLoading);
            generateButton.interactable = !isLoading;
            
            if (isLoading)
            {
                generateButton.GetComponentInChildren<TextMeshProUGUI>().text = "缝纫中...";
            }
            else
            {
                generateButton.GetComponentInChildren<TextMeshProUGUI>().text = "开始缝纫";
            }
        }
        
        /// <summary>
        /// 显示生成的图片
        /// </summary>
        public void DisplayGeneratedImage(Texture2D generatedTexture)
        {
            if (generatedTexture != null)
            {
                displayImage.texture = generatedTexture;
            }
        }
        
        /// <summary>
        /// 显示结果面板
        /// </summary>
        public void ShowResult(string resultMessage, int earnedGold)
        {
            resultPanel.SetActive(true);
            resultText.text = $"{resultMessage}\n\n获得金币: {earnedGold}";
        }
        
        /// <summary>
        /// 隐藏结果面板
        /// </summary>
        public void HideResult()
        {
            resultPanel.SetActive(false);
        }
        
        /// <summary>
        /// 检查是否可以开始生成
        /// </summary>
        public void UpdateGenerateButtonState(int selectedCardsCount, int minRequired)
        {
            bool canGenerate = selectedCardsCount >= minRequired;
            generateButton.interactable = canGenerate;
            
            if (!canGenerate)
            {
                generateButton.GetComponentInChildren<TextMeshProUGUI>().text = 
                    $"需要至少{minRequired}张卡牌";
            }
            else
            {
                generateButton.GetComponentInChildren<TextMeshProUGUI>().text = "开始缝纫";
            }
        }
        
        private void OnGenerateClicked()
        {
            gameController?.StartGeneration();
        }
        
        private void OnNextCustomerClicked()
        {
            gameController?.NextCustomer();
            HideResult();
        }
    }
}