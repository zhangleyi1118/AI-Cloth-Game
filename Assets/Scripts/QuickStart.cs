using UnityEngine;
using MagicTailor.Data;

namespace MagicTailor
{
    /// <summary>
    /// 快速启动脚本 - 用于快速测试游戏功能
    /// </summary>
    public class QuickStart : MonoBehaviour
    {
        [Header("快速测试设置")]
        public bool autoCreateGameConfig = true;
        public bool enableDebugMode = true;
        
        void Start()
        {
            if (enableDebugMode)
            {
                Debug.Log("=== 魔法裁缝铺快速启动 ===");
            }
            
            // 检查是否需要创建GameConfig
            if (autoCreateGameConfig)
            {
                CheckAndCreateGameConfig();
            }
            
            // 验证场景设置
            ValidateSceneSetup();
        }
        
        void CheckAndCreateGameConfig()
        {
            GameConfig config = Resources.Load<GameConfig>("GameConfig");
            if (config == null)
            {
                if (enableDebugMode)
                {
                    Debug.LogWarning("未找到GameConfig，请使用 Magic Tailor > Setup Wizard 创建游戏配置");
                }
            }
            else
            {
                if (enableDebugMode)
                {
                    Debug.Log("GameConfig已加载，包含 " + config.allCards.Count + " 张卡牌");
                }
            }
        }
        
        void ValidateSceneSetup()
        {
            bool hasGameController = FindObjectOfType<GameController>() != null;
            bool hasCanvas = FindObjectOfType<Canvas>() != null;
            bool hasEventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null;
            
            if (enableDebugMode)
            {
                Debug.Log($"场景验证结果:");
                Debug.Log($"- GameController: {(hasGameController ? "✓" : "✗")}");
                Debug.Log($"- Canvas: {(hasCanvas ? "✓" : "✗")}");
                Debug.Log($"- EventSystem: {(hasEventSystem ? "✓" : "✗")}");
                
                if (!hasGameController || !hasCanvas || !hasEventSystem)
                {
                    Debug.LogWarning("场景设置不完整，请使用 Magic Tailor > Setup Wizard 进行自动设置");
                }
                else
                {
                    Debug.Log("✓ 场景设置完整，游戏可以正常运行！");
                }
            }
        }
        
        /// <summary>
        /// 在Inspector中显示的快速设置按钮
        /// </summary>
        [ContextMenu("快速设置场景")]
        void QuickSetupScene()
        {
            Debug.Log("请使用菜单栏 Magic Tailor > Setup Wizard 进行完整设置");
        }
        
        /// <summary>
        /// 显示游戏控制提示
        /// </summary>
        [ContextMenu("显示游戏说明")]
        void ShowGameInstructions()
        {
            Debug.Log("=== 魔法裁缝铺游戏说明 ===");
            Debug.Log("1. 拖拽卡牌到合成槽中");
            Debug.Log("2. 至少选择3张卡牌");
            Debug.Log("3. 点击'开始缝纫'按钮");
            Debug.Log("4. 等待AI生成服装图片");
            Debug.Log("5. 查看评分和奖励");
            Debug.Log("6. 点击'下一位顾客'继续游戏");
        }
    }
}