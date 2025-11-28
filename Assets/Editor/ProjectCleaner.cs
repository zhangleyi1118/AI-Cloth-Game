using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace MagicTailor.Editor
{
    /// <summary>
    /// 项目清理工具 - 帮助重置到干净状态进行手动配置
    /// </summary>
    public class ProjectCleaner : EditorWindow
    {
        [MenuItem("Magic Tailor/Project Cleaner")]
        public static void ShowWindow()
        {
            GetWindow<ProjectCleaner>("项目清理工具");
        }
        
        void OnGUI()
        {
            GUILayout.Label("魔法裁缝铺项目清理工具", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox("此工具将帮助你清理场景，回到干净状态进行手动配置", MessageType.Info);
            GUILayout.Space(10);
            
            if (GUILayout.Button("清理当前场景"))
            {
                CleanCurrentScene();
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("删除自动生成的预制体"))
            {
                CleanPrefabs();
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("删除GameConfig资源"))
            {
                CleanGameConfig();
            }
            
            GUILayout.Space(20);
            
            EditorGUILayout.HelpBox("清理完成后，请参考以下文档进行手动配置：", MessageType.Warning);
            
            if (GUILayout.Button("打开配置文档"))
            {
                OpenConfigurationGuide();
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("显示手动配置步骤"))
            {
                ShowManualSteps();
            }
        }
        
        void CleanCurrentScene()
        {
            if (EditorUtility.DisplayDialog("确认清理", "这将删除场景中所有自动生成的UI和游戏对象。确定继续吗？", "确定", "取消"))
            {
                // 删除主要的游戏对象
                DeleteGameObject("Main Canvas");
                DeleteGameObject("Game Controller");
                DeleteGameObject("Card Manager");
                DeleteGameObject("EventSystem");
                
                // 删除可能的测试对象
                DeleteGameObject("QuickStart");
                DeleteGameObject("CompilationValidator");
                
                Debug.Log("✓ 场景清理完成！现在可以开始手动配置。");
                
                // 保存场景
                EditorSceneManager.SaveOpenScenes();
            }
        }
        
        void DeleteGameObject(string objectName)
        {
            GameObject obj = GameObject.Find(objectName);
            if (obj != null)
            {
                DestroyImmediate(obj);
                Debug.Log($"删除了对象: {objectName}");
            }
        }
        
        void CleanPrefabs()
        {
            if (EditorUtility.DisplayDialog("确认删除", "这将删除自动生成的预制体文件。确定继续吗？", "确定", "取消"))
            {
                string[] prefabPaths = {
                    "Assets/Prefabs/CardPrefab.prefab",
                    "Assets/Prefabs/CraftingSlotPrefab.prefab"
                };
                
                foreach (string path in prefabPaths)
                {
                    if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                    {
                        AssetDatabase.DeleteAsset(path);
                        Debug.Log($"删除了预制体: {path}");
                    }
                }
                
                // 如果Prefabs文件夹为空，也删除它
                if (AssetDatabase.IsValidFolder("Assets/Prefabs"))
                {
                    string[] remainingAssets = AssetDatabase.FindAssets("", new[] { "Assets/Prefabs" });
                    if (remainingAssets.Length == 0)
                    {
                        AssetDatabase.DeleteAsset("Assets/Prefabs");
                        Debug.Log("删除了空的Prefabs文件夹");
                    }
                }
                
                AssetDatabase.Refresh();
                Debug.Log("✓ 预制体清理完成！");
            }
        }
        
        void CleanGameConfig()
        {
            if (EditorUtility.DisplayDialog("确认删除", "这将删除GameConfig配置文件。确定继续吗？", "确定", "取消"))
            {
                string configPath = "Assets/GameConfig.asset";
                if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(configPath) != null)
                {
                    AssetDatabase.DeleteAsset(configPath);
                    Debug.Log("删除了GameConfig.asset");
                }
                
                AssetDatabase.Refresh();
                Debug.Log("✓ GameConfig清理完成！");
            }
        }
        
        void OpenConfigurationGuide()
        {
            string guidePath = Application.dataPath.Replace("/Assets", "/Unity配置指南.md");
            if (System.IO.File.Exists(guidePath))
            {
                Application.OpenURL("file://" + guidePath);
                Debug.Log("已打开配置指南: " + guidePath);
            }
            else
            {
                Debug.LogError("配置指南文件未找到: " + guidePath);
            }
        }
        
        void ShowManualSteps()
        {
            Debug.Log("=== 魔法裁缝铺手动配置步骤 ===");
            Debug.Log("");
            Debug.Log("📋 第一步：项目准备");
            Debug.Log("1. 确保Unity版本为2022.3 LTS或更高");
            Debug.Log("2. 安装TextMeshPro包 (Window > TextMeshPro > Import TMP Essential Resources)");
            Debug.Log("");
            Debug.Log("📋 第二步：创建主画布");
            Debug.Log("1. 右键Hierarchy > UI > Canvas，命名为'Main Canvas'");
            Debug.Log("2. 设置Canvas Scaler: Scale With Screen Size, 1920x1080, Match 0.5");
            Debug.Log("3. 如果没有EventSystem，创建一个 (右键Hierarchy > UI > Event System)");
            Debug.Log("");
            Debug.Log("📋 第三步：创建UI布局");
            Debug.Log("详细的UI布局结构请参考 Unity配置指南.md 文档");
            Debug.Log("");
            Debug.Log("📋 第四步：创建预制体");
            Debug.Log("1. 创建卡牌预制体 (70x90像素)");
            Debug.Log("2. 创建合成槽预制体 (80x80像素)");
            Debug.Log("");
            Debug.Log("📋 第五步：设置游戏系统");
            Debug.Log("1. 创建GameConfig资源");
            Debug.Log("2. 设置GameController");
            Debug.Log("3. 配置各个管理器组件");
            Debug.Log("");
            Debug.Log("📖 完整详细步骤请查看: Unity配置指南.md");
        }
    }
}