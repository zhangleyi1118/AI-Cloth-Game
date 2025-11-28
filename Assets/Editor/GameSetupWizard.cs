using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using MagicTailor.Data;
using MagicTailor.UI;
using MagicTailor.Systems;

namespace MagicTailor.Editor
{
    /// <summary>
    /// 游戏设置向导 - 帮助快速设置游戏场景
    /// </summary>
    public class GameSetupWizard : EditorWindow
    {
        private GameConfig gameConfig;
        private bool showCardSetup = true;
        private bool showUISetup = true;
        private bool showPrefabSetup = true;
        
        [MenuItem("Magic Tailor/Setup Wizard")]
        public static void ShowWindow()
        {
            GetWindow<GameSetupWizard>("魔法裁缝铺设置向导");
        }
        
        void OnGUI()
        {
            GUILayout.Label("魔法裁缝铺游戏设置向导", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            // 游戏配置
            EditorGUILayout.LabelField("游戏配置", EditorStyles.boldLabel);
            gameConfig = (GameConfig)EditorGUILayout.ObjectField("Game Config", gameConfig, typeof(GameConfig), false);
            
            if (gameConfig == null)
            {
                if (GUILayout.Button("创建游戏配置"))
                {
                    CreateGameConfig();
                }
            }
            
            GUILayout.Space(10);
            
            // 快速设置按钮
            if (GUILayout.Button("自动设置完整场景"))
            {
                SetupCompleteScene();
            }
            
            GUILayout.Space(10);
            
            // 分步设置
            showUISetup = EditorGUILayout.Foldout(showUISetup, "UI设置");
            if (showUISetup)
            {
                EditorGUI.indentLevel++;
                if (GUILayout.Button("创建主UI画布"))
                {
                    CreateMainCanvas();
                }
                if (GUILayout.Button("设置UI布局"))
                {
                    SetupUILayout();
                }
                EditorGUI.indentLevel--;
            }
            
            showPrefabSetup = EditorGUILayout.Foldout(showPrefabSetup, "预制体设置");
            if (showPrefabSetup)
            {
                EditorGUI.indentLevel++;
                if (GUILayout.Button("创建卡牌预制体"))
                {
                    CreateCardPrefab();
                }
                if (GUILayout.Button("创建合成槽预制体"))
                {
                    CreateCraftingSlotPrefab();
                }
                EditorGUI.indentLevel--;
            }
            
            showCardSetup = EditorGUILayout.Foldout(showCardSetup, "游戏系统设置");
            if (showCardSetup)
            {
                EditorGUI.indentLevel++;
                if (GUILayout.Button("设置游戏控制器"))
                {
                    SetupGameController();
                }
                if (GUILayout.Button("设置卡牌管理器"))
                {
                    SetupCardManager();
                }
                EditorGUI.indentLevel--;
            }
        }
        
        void CreateGameConfig()
        {
            gameConfig = CreateInstance<GameConfig>();
            AssetDatabase.CreateAsset(gameConfig, "Assets/GameConfig.asset");
            AssetDatabase.SaveAssets();
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = gameConfig;
        }
        
        void SetupCompleteScene()
        {
            if (gameConfig == null)
            {
                CreateGameConfig();
            }
            
            CreateMainCanvas();
            SetupUILayout();
            CreateCardPrefab();
            CreateCraftingSlotPrefab();
            SetupGameController();
            SetupCardManager();
            
            Debug.Log("完整场景设置完成！");
        }
        
        void CreateMainCanvas()
        {
            // 创建主画布
            GameObject canvasGO = new GameObject("Main Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGO.AddComponent<GraphicRaycaster>();
            
            // 创建EventSystem
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystemGO = new GameObject("EventSystem");
                eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            
            Debug.Log("主画布创建完成");
        }
        
        void SetupUILayout()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("请先创建主画布");
                return;
            }
            
            // 创建背景
            GameObject backgroundGO = new GameObject("Background");
            backgroundGO.transform.SetParent(canvas.transform, false);
            Image backgroundImage = backgroundGO.AddComponent<Image>();
            backgroundImage.color = new Color(0.2f, 0.3f, 0.5f, 1f);
            
            RectTransform backgroundRect = backgroundGO.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;
            
            // 创建游戏区域
            GameObject gameAreaGO = new GameObject("Game Area");
            gameAreaGO.transform.SetParent(canvas.transform, false);
            HorizontalLayoutGroup gameAreaLayout = gameAreaGO.AddComponent<HorizontalLayoutGroup>();
            gameAreaLayout.spacing = 20;
            gameAreaLayout.padding = new RectOffset(20, 20, 20, 20);
            
            RectTransform gameAreaRect = gameAreaGO.GetComponent<RectTransform>();
            gameAreaRect.anchorMin = Vector2.zero;
            gameAreaRect.anchorMax = Vector2.one;
            gameAreaRect.offsetMin = Vector2.zero;
            gameAreaRect.offsetMax = Vector2.zero;
            
            // 左侧面板（展示区）
            CreateLeftPanel(gameAreaGO);
            
            // 右侧面板（操作区）
            CreateRightPanel(gameAreaGO);
            
            Debug.Log("UI布局设置完成");
        }
        
        void CreateLeftPanel(GameObject parent)
        {
            GameObject leftPanelGO = new GameObject("Left Panel");
            leftPanelGO.transform.SetParent(parent.transform, false);
            
            VerticalLayoutGroup leftLayout = leftPanelGO.AddComponent<VerticalLayoutGroup>();
            leftLayout.spacing = 10;
            leftLayout.childAlignment = TextAnchor.MiddleCenter;
            
            LayoutElement leftLayoutElement = leftPanelGO.AddComponent<LayoutElement>();
            leftLayoutElement.flexibleWidth = 1f;
            
            // 显示图片区域
            GameObject displayImageGO = new GameObject("Display Image");
            displayImageGO.transform.SetParent(leftPanelGO.transform, false);
            RawImage displayImage = displayImageGO.AddComponent<RawImage>();
            displayImage.color = Color.gray;
            
            LayoutElement displayLayoutElement = displayImageGO.AddComponent<LayoutElement>();
            displayLayoutElement.preferredWidth = 400;
            displayLayoutElement.preferredHeight = 600;
            
            // 加载动画
            GameObject loadingGO = new GameObject("Loading Spinner");
            loadingGO.transform.SetParent(displayImageGO.transform, false);
            Image loadingImage = loadingGO.AddComponent<Image>();
            loadingImage.color = Color.white;
            
            RectTransform loadingRect = loadingGO.GetComponent<RectTransform>();
            loadingRect.anchorMin = new Vector2(0.5f, 0.5f);
            loadingRect.anchorMax = new Vector2(0.5f, 0.5f);
            loadingRect.sizeDelta = new Vector2(50, 50);
            
            loadingGO.SetActive(false);
        }
        
        void CreateRightPanel(GameObject parent)
        {
            GameObject rightPanelGO = new GameObject("Right Panel");
            rightPanelGO.transform.SetParent(parent.transform, false);
            
            VerticalLayoutGroup rightLayout = rightPanelGO.AddComponent<VerticalLayoutGroup>();
            rightLayout.spacing = 15;
            rightLayout.padding = new RectOffset(10, 10, 10, 10);
            
            LayoutElement rightLayoutElement = rightPanelGO.AddComponent<LayoutElement>();
            rightLayoutElement.flexibleWidth = 1f;
            
            // 对话框
            CreateDialogueBox(rightPanelGO);
            
            // 合成槽区域
            CreateCraftingArea(rightPanelGO);
            
            // 手牌区域
            CreateHandArea(rightPanelGO);
            
            // 生成按钮
            CreateGenerateButton(rightPanelGO);
            
            // 游戏信息
            CreateGameInfo(rightPanelGO);
        }
        
        void CreateDialogueBox(GameObject parent)
        {
            GameObject dialogueGO = new GameObject("Dialogue Box");
            dialogueGO.transform.SetParent(parent.transform, false);
            
            Image dialogueImage = dialogueGO.AddComponent<Image>();
            dialogueImage.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            LayoutElement dialogueLayoutElement = dialogueGO.AddComponent<LayoutElement>();
            dialogueLayoutElement.preferredHeight = 120;
            
            // NPC名字
            GameObject npcNameGO = new GameObject("NPC Name");
            npcNameGO.transform.SetParent(dialogueGO.transform, false);
            TextMeshProUGUI npcNameText = npcNameGO.AddComponent<TextMeshProUGUI>();
            npcNameText.text = "NPC名字";
            npcNameText.fontSize = 18;
            npcNameText.color = Color.yellow;
            
            RectTransform npcNameRect = npcNameGO.GetComponent<RectTransform>();
            npcNameRect.anchorMin = new Vector2(0, 0.7f);
            npcNameRect.anchorMax = new Vector2(1, 1);
            npcNameRect.offsetMin = new Vector2(10, 0);
            npcNameRect.offsetMax = new Vector2(-10, -5);
            
            // 对话文本
            GameObject dialogueTextGO = new GameObject("Dialogue Text");
            dialogueTextGO.transform.SetParent(dialogueGO.transform, false);
            TextMeshProUGUI dialogueText = dialogueTextGO.AddComponent<TextMeshProUGUI>();
            dialogueText.text = "请选择卡牌来制作我需要的服装...";
            dialogueText.fontSize = 14;
            dialogueText.color = Color.white;
            
            RectTransform dialogueTextRect = dialogueTextGO.GetComponent<RectTransform>();
            dialogueTextRect.anchorMin = new Vector2(0, 0);
            dialogueTextRect.anchorMax = new Vector2(1, 0.7f);
            dialogueTextRect.offsetMin = new Vector2(10, 5);
            dialogueTextRect.offsetMax = new Vector2(-10, 0);
        }
        
        void CreateCraftingArea(GameObject parent)
        {
            GameObject craftingAreaGO = new GameObject("Crafting Area");
            craftingAreaGO.transform.SetParent(parent.transform, false);
            
            HorizontalLayoutGroup craftingLayout = craftingAreaGO.AddComponent<HorizontalLayoutGroup>();
            craftingLayout.spacing = 10;
            craftingLayout.childAlignment = TextAnchor.MiddleCenter;
            
            LayoutElement craftingLayoutElement = craftingAreaGO.AddComponent<LayoutElement>();
            craftingLayoutElement.preferredHeight = 100;
            
            // 创建5个合成槽
            for (int i = 0; i < 5; i++)
            {
                GameObject slotGO = new GameObject($"Crafting Slot {i + 1}");
                slotGO.transform.SetParent(craftingAreaGO.transform, false);
                
                Image slotImage = slotGO.AddComponent<Image>();
                slotImage.color = Color.gray;
                
                LayoutElement slotLayoutElement = slotGO.AddComponent<LayoutElement>();
                slotLayoutElement.preferredWidth = 80;
                slotLayoutElement.preferredHeight = 80;
                
                slotGO.AddComponent<CraftingSlot>();
            }
        }
        
        void CreateHandArea(GameObject parent)
        {
            GameObject handAreaGO = new GameObject("Hand Area");
            handAreaGO.transform.SetParent(parent.transform, false);
            
            GridLayoutGroup handLayout = handAreaGO.AddComponent<GridLayoutGroup>();
            handLayout.cellSize = new Vector2(70, 90);
            handLayout.spacing = new Vector2(5, 5);
            handLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            handLayout.constraintCount = 5;
            
            LayoutElement handLayoutElement = handAreaGO.AddComponent<LayoutElement>();
            handLayoutElement.preferredHeight = 200;
            handLayoutElement.flexibleHeight = 1f;
        }
        
        void CreateGenerateButton(GameObject parent)
        {
            GameObject buttonGO = new GameObject("Generate Button");
            buttonGO.transform.SetParent(parent.transform, false);
            
            Image buttonImage = buttonGO.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            
            Button button = buttonGO.AddComponent<Button>();
            
            LayoutElement buttonLayoutElement = buttonGO.AddComponent<LayoutElement>();
            buttonLayoutElement.preferredHeight = 50;
            
            // 按钮文本
            GameObject buttonTextGO = new GameObject("Button Text");
            buttonTextGO.transform.SetParent(buttonGO.transform, false);
            TextMeshProUGUI buttonText = buttonTextGO.AddComponent<TextMeshProUGUI>();
            buttonText.text = "开始缝纫";
            buttonText.fontSize = 18;
            buttonText.color = Color.white;
            buttonText.alignment = TextAlignmentOptions.Center;
            
            RectTransform buttonTextRect = buttonTextGO.GetComponent<RectTransform>();
            buttonTextRect.anchorMin = Vector2.zero;
            buttonTextRect.anchorMax = Vector2.one;
            buttonTextRect.offsetMin = Vector2.zero;
            buttonTextRect.offsetMax = Vector2.zero;
        }
        
        void CreateGameInfo(GameObject parent)
        {
            GameObject gameInfoGO = new GameObject("Game Info");
            gameInfoGO.transform.SetParent(parent.transform, false);
            
            HorizontalLayoutGroup infoLayout = gameInfoGO.AddComponent<HorizontalLayoutGroup>();
            infoLayout.spacing = 20;
            
            LayoutElement infoLayoutElement = gameInfoGO.AddComponent<LayoutElement>();
            infoLayoutElement.preferredHeight = 30;
            
            // 金币显示
            GameObject goldGO = new GameObject("Gold Text");
            goldGO.transform.SetParent(gameInfoGO.transform, false);
            TextMeshProUGUI goldText = goldGO.AddComponent<TextMeshProUGUI>();
            goldText.text = "金币: 500";
            goldText.fontSize = 16;
            goldText.color = Color.yellow;
            
            // 分数显示
            GameObject scoreGO = new GameObject("Score Text");
            scoreGO.transform.SetParent(gameInfoGO.transform, false);
            TextMeshProUGUI scoreText = scoreGO.AddComponent<TextMeshProUGUI>();
            scoreText.text = "匹配度: 0%";
            scoreText.fontSize = 16;
            scoreText.color = Color.white;
        }
        
        void CreateCardPrefab()
        {
            GameObject cardGO = new GameObject("Card Prefab");
            
            // 添加基础组件
            Image cardImage = cardGO.AddComponent<Image>();
            cardImage.color = Color.white;
            
            RectTransform cardRect = cardGO.GetComponent<RectTransform>();
            cardRect.sizeDelta = new Vector2(70, 90);
            
            cardGO.AddComponent<CanvasGroup>();
            cardGO.AddComponent<CardUI>();
            
            // 卡牌名称文本
            GameObject cardNameGO = new GameObject("Card Name");
            cardNameGO.transform.SetParent(cardGO.transform, false);
            TextMeshProUGUI cardNameText = cardNameGO.AddComponent<TextMeshProUGUI>();
            cardNameText.text = "卡牌名称";
            cardNameText.fontSize = 10;
            cardNameText.color = Color.black;
            cardNameText.alignment = TextAlignmentOptions.Center;
            
            RectTransform cardNameRect = cardNameGO.GetComponent<RectTransform>();
            cardNameRect.anchorMin = new Vector2(0, 0);
            cardNameRect.anchorMax = new Vector2(1, 0.3f);
            cardNameRect.offsetMin = Vector2.zero;
            cardNameRect.offsetMax = Vector2.zero;
            
            // 保存为预制体
            string prefabPath = "Assets/Prefabs/CardPrefab.prefab";
            System.IO.Directory.CreateDirectory("Assets/Prefabs");
            PrefabUtility.SaveAsPrefabAsset(cardGO, prefabPath);
            DestroyImmediate(cardGO);
            
            Debug.Log("卡牌预制体创建完成: " + prefabPath);
        }
        
        void CreateCraftingSlotPrefab()
        {
            GameObject slotGO = new GameObject("Crafting Slot Prefab");
            
            Image slotImage = slotGO.AddComponent<Image>();
            slotImage.color = Color.gray;
            
            RectTransform slotRect = slotGO.GetComponent<RectTransform>();
            slotRect.sizeDelta = new Vector2(80, 80);
            
            slotGO.AddComponent<CraftingSlot>();
            
            // 保存为预制体
            string prefabPath = "Assets/Prefabs/CraftingSlotPrefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(slotGO, prefabPath);
            DestroyImmediate(slotGO);
            
            Debug.Log("合成槽预制体创建完成: " + prefabPath);
        }
        
        void SetupGameController()
        {
            GameObject gameControllerGO = new GameObject("Game Controller");
            GameController gameController = gameControllerGO.AddComponent<GameController>();
            gameController.gameConfig = gameConfig;
            
            // 自动连接UI组件
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager == null)
            {
                uiManager = gameControllerGO.AddComponent<UIManager>();
            }
            gameController.uiManager = uiManager;
            
            // 添加其他系统组件
            gameController.aiGenerator = gameControllerGO.AddComponent<AIImageGenerator>();
            gameController.scoreSystem = gameControllerGO.AddComponent<ScoreSystem>();
            
            Debug.Log("游戏控制器设置完成");
        }
        
        void SetupCardManager()
        {
            GameObject cardManagerGO = FindObjectOfType<GameController>()?.gameObject;
            if (cardManagerGO == null)
            {
                cardManagerGO = new GameObject("Card Manager");
            }
            
            CardManager cardManager = cardManagerGO.GetComponent<CardManager>();
            if (cardManager == null)
            {
                cardManager = cardManagerGO.AddComponent<CardManager>();
            }
            
            cardManager.gameConfig = gameConfig;
            
            Debug.Log("卡牌管理器设置完成");
        }
    }
}