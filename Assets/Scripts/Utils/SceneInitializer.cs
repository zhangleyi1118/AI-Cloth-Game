using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MagicTailor.UI;
using MagicTailor.Systems;

namespace MagicTailor.Utils
{
    /// <summary>
    /// 场景初始化器 - 在运行时自动连接组件引用
    /// </summary>
    public class SceneInitializer : MonoBehaviour
    {
        [Header("自动连接设置")]
        public bool autoConnectOnStart = true;
        public bool showDebugInfo = true;
        
        void Start()
        {
            if (autoConnectOnStart)
            {
                AutoConnectComponents();
            }
        }
        
        /// <summary>
        /// 自动连接所有组件引用
        /// </summary>
        [ContextMenu("Auto Connect Components")]
        public void AutoConnectComponents()
        {
            Debug.Log("开始自动连接组件...");
            
            // 连接GameController
            ConnectGameController();
            
            // 连接UIManager
            ConnectUIManager();
            
            // 连接CardManager
            ConnectCardManager();
            
            Debug.Log("组件自动连接完成！");
        }
        
        void ConnectGameController()
        {
            GameController gameController = FindObjectOfType<GameController>();
            if (gameController == null)
            {
                if (showDebugInfo) Debug.LogWarning("未找到GameController组件");
                return;
            }
            
            // 连接系统组件
            if (gameController.uiManager == null)
                gameController.uiManager = FindObjectOfType<UIManager>();
            
            if (gameController.cardManager == null)
                gameController.cardManager = FindObjectOfType<CardManager>();
            
            if (gameController.aiGenerator == null)
                gameController.aiGenerator = FindObjectOfType<AIImageGenerator>();
            
            if (gameController.scoreSystem == null)
                gameController.scoreSystem = FindObjectOfType<ScoreSystem>();
            
            if (showDebugInfo) Debug.Log("GameController连接完成");
        }
        
        void ConnectUIManager()
        {
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager == null)
            {
                if (showDebugInfo) Debug.LogWarning("未找到UIManager组件");
                return;
            }
            
            // 自动查找UI组件
            if (uiManager.displayImage == null)
                uiManager.displayImage = FindComponentByName<RawImage>("Display Image");
            
            if (uiManager.loadingSpinner == null)
            {
                GameObject spinner = GameObject.Find("Loading Spinner");
                if (spinner != null) uiManager.loadingSpinner = spinner;
            }
            
            if (uiManager.npcNameText == null)
                uiManager.npcNameText = FindComponentByName<TextMeshProUGUI>("NPC Name");
            
            if (uiManager.dialogueText == null)
                uiManager.dialogueText = FindComponentByName<TextMeshProUGUI>("Dialogue Text");
            
            if (uiManager.generateButton == null)
                uiManager.generateButton = FindComponentByName<Button>("Generate Button");
            
            if (uiManager.goldText == null)
                uiManager.goldText = FindComponentByName<TextMeshProUGUI>("Gold Text");
            
            if (uiManager.scoreText == null)
                uiManager.scoreText = FindComponentByName<TextMeshProUGUI>("Score Text");
            
            if (uiManager.resultPanel == null)
            {
                GameObject panel = GameObject.Find("Result Panel");
                if (panel != null) uiManager.resultPanel = panel;
            }
            
            if (uiManager.resultText == null)
                uiManager.resultText = FindComponentByName<TextMeshProUGUI>("Result Text");
            
            if (uiManager.nextCustomerButton == null)
                uiManager.nextCustomerButton = FindComponentByName<Button>("Next Customer Button");
            
            if (showDebugInfo) Debug.Log("UIManager连接完成");
        }
        
        void ConnectCardManager()
        {
            CardManager cardManager = FindObjectOfType<CardManager>();
            if (cardManager == null)
            {
                if (showDebugInfo) Debug.LogWarning("未找到CardManager组件");
                return;
            }
            
            // 连接手牌区域
            if (cardManager.handCardsParent == null)
            {
                GameObject handArea = GameObject.Find("Hand Area");
                if (handArea != null) cardManager.handCardsParent = handArea.transform;
            }
            
            // 连接合成槽
            if (cardManager.craftingSlots == null || cardManager.craftingSlots.Length == 0)
            {
                CraftingSlot[] slots = FindObjectsOfType<CraftingSlot>();
                cardManager.craftingSlots = slots;
            }
            
            if (showDebugInfo) Debug.Log("CardManager连接完成");
        }
        
        /// <summary>
        /// 根据名称查找组件
        /// </summary>
        T FindComponentByName<T>(string objectName) where T : Component
        {
            GameObject obj = GameObject.Find(objectName);
            if (obj != null)
            {
                return obj.GetComponent<T>();
            }
            return null;
        }
        
        /// <summary>
        /// 验证所有连接是否正确
        /// </summary>
        [ContextMenu("Validate Connections")]
        public void ValidateConnections()
        {
            Debug.Log("开始验证组件连接...");
            
            bool allValid = true;
            
            // 验证GameController
            GameController gameController = FindObjectOfType<GameController>();
            if (gameController == null)
            {
                Debug.LogError("缺少GameController组件！");
                allValid = false;
            }
            else
            {
                if (gameController.gameConfig == null)
                {
                    Debug.LogWarning("GameController缺少GameConfig引用");
                    allValid = false;
                }
                if (gameController.uiManager == null)
                {
                    Debug.LogWarning("GameController缺少UIManager引用");
                    allValid = false;
                }
                if (gameController.cardManager == null)
                {
                    Debug.LogWarning("GameController缺少CardManager引用");
                    allValid = false;
                }
            }
            
            // 验证UIManager
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager == null)
            {
                Debug.LogError("缺少UIManager组件！");
                allValid = false;
            }
            else
            {
                if (uiManager.displayImage == null)
                    Debug.LogWarning("UIManager缺少displayImage引用");
                if (uiManager.generateButton == null)
                    Debug.LogWarning("UIManager缺少generateButton引用");
                // ... 其他验证
            }
            
            // 验证CardManager
            CardManager cardManager = FindObjectOfType<CardManager>();
            if (cardManager == null)
            {
                Debug.LogError("缺少CardManager组件！");
                allValid = false;
            }
            else
            {
                if (cardManager.gameConfig == null)
                    Debug.LogWarning("CardManager缺少GameConfig引用");
                if (cardManager.handCardsParent == null)
                    Debug.LogWarning("CardManager缺少handCardsParent引用");
                if (cardManager.cardPrefab == null)
                    Debug.LogWarning("CardManager缺少cardPrefab引用");
            }
            
            if (allValid)
            {
                Debug.Log("✓ 所有组件连接验证通过！");
            }
            else
            {
                Debug.LogWarning("⚠ 发现一些连接问题，请检查上述警告信息");
            }
        }
    }
}