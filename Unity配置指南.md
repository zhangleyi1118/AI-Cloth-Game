# 魔法裁缝铺 Unity 配置指南

## 1. 项目准备

### 1.1 Unity版本要求
- Unity 2022.3 LTS 或更高版本
- 确保安装了 TextMeshPro 包

### 1.2 必需的包
在 Package Manager 中安装以下包：
- TextMeshPro
- UI Toolkit（可选，用于更现代的UI）

## 2. 快速设置（推荐）

### 2.1 使用设置向导
1. 在Unity菜单栏选择 `Magic Tailor > Setup Wizard`
2. 点击 "创建游戏配置" 按钮
3. 点击 "自动设置完整场景" 按钮
4. 等待设置完成

### 2.2 手动连接组件
设置向导完成后，你需要手动连接一些引用：

1. 找到 `Game Controller` 对象
2. 在 Inspector 中设置以下引用：
   - `UI Manager`: 拖拽场景中的 UIManager 组件
   - `Card Manager`: 拖拽场景中的 CardManager 组件
   - `AI Generator`: 应该已经自动添加
   - `Score System`: 应该已经自动添加

## 3. 手动设置（详细步骤）

如果你想手动设置每个部分，请按照以下步骤：

### 3.1 创建主画布

1. **创建Canvas**
   - 右键 Hierarchy > UI > Canvas
   - 命名为 "Main Canvas"
   - Canvas Scaler 设置：
     - UI Scale Mode: Scale With Screen Size
     - Reference Resolution: 1920x1080
     - Screen Match Mode: Match Width Or Height
     - Match: 0.5

2. **创建EventSystem**
   - 如果场景中没有，右键 Hierarchy > UI > Event System

### 3.2 UI布局结构

按照以下层级结构创建UI：

```
Main Canvas
├── Background (Image - 全屏背景)
├── Game Area (HorizontalLayoutGroup)
│   ├── Left Panel (VerticalLayoutGroup)
│   │   ├── Display Image (RawImage - 512x768)
│   │   └── Loading Spinner (Image - 50x50, 默认隐藏)
│   └── Right Panel (VerticalLayoutGroup)
│       ├── Dialogue Box (Image + 2个Text组件)
│       ├── Crafting Area (HorizontalLayoutGroup + 5个合成槽)
│       ├── Hand Area (GridLayoutGroup)
│       ├── Generate Button (Button + Text)
│       └── Game Info (HorizontalLayoutGroup + 2个Text)
└── Result Panel (默认隐藏)
    ├── Result Text (TextMeshProUGUI)
    └── Next Customer Button (Button)
```

### 3.3 详细UI组件设置

#### Background (背景)
- 组件: Image
- Anchor: Stretch (全屏)
- Color: 深蓝色 (0.2, 0.3, 0.5, 1)

#### Game Area (游戏区域)
- 组件: HorizontalLayoutGroup
- Spacing: 20
- Padding: 20 (所有边)
- Child Alignment: Middle Center

#### Left Panel (左侧面板)
- 组件: VerticalLayoutGroup + LayoutElement
- Flexible Width: 1
- Spacing: 10
- Child Alignment: Middle Center

#### Display Image (显示图片)
- 组件: RawImage + LayoutElement
- Preferred Size: 400x600
- Color: 灰色 (占位)

#### Loading Spinner (加载动画)
- 父对象: Display Image
- 组件: Image
- Size: 50x50
- Position: 居中
- 默认状态: 隐藏

#### Right Panel (右侧面板)
- 组件: VerticalLayoutGroup + LayoutElement
- Flexible Width: 1
- Spacing: 15
- Padding: 10 (所有边)

#### Dialogue Box (对话框)
- 组件: Image + LayoutElement
- Preferred Height: 120
- Color: 半透明黑色 (0.1, 0.1, 0.1, 0.8)
- 子对象:
  - NPC Name (TextMeshProUGUI): 黄色，18号字体
  - Dialogue Text (TextMeshProUGUI): 白色，14号字体

#### Crafting Area (合成区域)
- 组件: HorizontalLayoutGroup + LayoutElement
- Preferred Height: 100
- Spacing: 10
- 包含5个合成槽，每个80x80像素

#### Hand Area (手牌区域)
- 组件: GridLayoutGroup + LayoutElement
- Cell Size: 70x90
- Spacing: 5x5
- Constraint: Fixed Column Count (5)
- Preferred Height: 200
- Flexible Height: 1

#### Generate Button (生成按钮)
- 组件: Button + Image + LayoutElement
- Preferred Height: 50
- Color: 绿色 (0.2, 0.8, 0.2, 1)
- 子对象: Button Text (TextMeshProUGUI)

#### Game Info (游戏信息)
- 组件: HorizontalLayoutGroup + LayoutElement
- Preferred Height: 30
- Spacing: 20
- 子对象:
  - Gold Text: "金币: 500" (黄色)
  - Score Text: "匹配度: 0%" (白色)

### 3.4 创建预制体

#### 卡牌预制体 (CardPrefab)
1. 创建空GameObject，命名为 "Card"
2. 添加组件：
   - Image (背景)
   - CanvasGroup (用于拖拽效果)
   - CardUI (脚本)
3. 设置RectTransform: 70x90
4. 添加子对象 "Card Name" (TextMeshProUGUI)
5. 保存为预制体: `Assets/Prefabs/CardPrefab.prefab`

#### 合成槽预制体 (CraftingSlotPrefab)
1. 创建空GameObject，命名为 "CraftingSlot"
2. 添加组件：
   - Image (背景，灰色)
   - CraftingSlot (脚本)
3. 设置RectTransform: 80x80
4. 可选：添加移除按钮
5. 保存为预制体: `Assets/Prefabs/CraftingSlotPrefab.prefab`

### 3.5 设置游戏系统

#### 创建GameConfig资源
1. 右键 Project 窗口 > Create > Magic Tailor > Game Config
2. 命名为 "GameConfig"
3. 在Inspector中配置：
   - 添加默认卡牌数据
   - 添加NPC请求数据
   - 设置游戏参数

#### 设置GameController
1. 创建空GameObject，命名为 "Game Controller"
2. 添加以下脚本组件：
   - GameController
   - AIImageGenerator
   - ScoreSystem
3. 在GameController中设置引用：
   - Game Config: 拖拽创建的GameConfig资源
   - UI Manager: 拖拽场景中的UIManager组件
   - Card Manager: 拖拽场景中的CardManager组件

#### 设置CardManager
1. 在Game Controller对象上添加CardManager组件
2. 设置引用：
   - Game Config: 同上
   - Hand Cards Parent: 拖拽Hand Area对象
   - Card Prefab: 拖拽CardPrefab预制体
   - Crafting Slots: 拖拽所有合成槽对象

#### 设置UIManager
1. 在Game Controller对象上添加UIManager组件
2. 设置所有UI引用：
   - Display Image: 拖拽Display Image组件
   - Loading Spinner: 拖拽Loading Spinner对象
   - NPC Name Text: 拖拽NPC Name文本组件
   - Dialogue Text: 拖拽Dialogue Text文本组件
   - 等等...（按照脚本中的字段设置）

## 4. 美术资源准备

### 4.1 必需的图片资源
准备以下图片，建议尺寸512x768：

1. **Base Body (底图)**
   - 一个穿着简单内衣的角色立绘
   - 脸部要好看（AI生成时会保留）
   - 格式: PNG，透明背景

2. **Mask (遮罩图)**
   - 黑色区域: 不允许AI修改的部分（脸、手、背景）
   - 白色区域: 允许AI重新绘制的部分（身体、衣服）
   - 格式: PNG，黑白图

3. **Background (背景图)**
   - 店铺背景图
   - 建议尺寸: 1920x1080
   - 格式: PNG或JPG

### 4.2 导入资源
1. 将图片拖拽到 `Assets/Art/` 文件夹
2. 设置图片导入设置：
   - Texture Type: Sprite (2D and UI)
   - 对于RawImage使用的图片，设置为Default

### 4.3 在GameConfig中设置资源
1. 选择GameConfig资源
2. 在Inspector中设置：
   - Base Body Sprite: 拖拽底图
   - Mask Texture: 拖拽遮罩图
   - Background Sprite: 拖拽背景图

## 5. AI接口配置

### 5.1 配置API信息
在GameConfig中设置：
- AI Api Url: 你的AI服务API地址
- AI Api Key: 你的API密钥

### 5.2 支持的AI服务
代码支持以下类型的AI服务：
- Stable Diffusion API
- OpenAI DALL-E
- 其他兼容的图像生成API

### 5.3 测试模式
如果没有配置API，系统会自动使用模拟生成模式，生成测试用的渐变图片。

## 6. 测试和调试

### 6.1 运行测试
1. 点击Play按钮
2. 检查Console是否有错误信息
3. 测试UI交互：
   - 拖拽卡牌到合成槽
   - 点击生成按钮
   - 查看结果显示

### 6.2 常见问题解决

**问题1: 卡牌无法拖拽**
- 检查CardUI组件是否正确添加
- 确保Canvas有GraphicRaycaster组件
- 检查EventSystem是否存在

**问题2: UI布局错乱**
- 检查LayoutGroup组件设置
- 确保RectTransform的Anchor设置正确
- 检查LayoutElement的参数

**问题3: 脚本编译错误**
- 确保所有脚本文件都在正确的命名空间中
- 检查using语句是否完整
- 确保TextMeshPro包已安装

**问题4: AI生成失败**
- 检查API配置是否正确
- 查看Console中的错误信息
- 确保网络连接正常

## 7. 扩展和自定义

### 7.1 添加新卡牌
1. 在GameConfig中添加新的CardData
2. 设置卡牌属性：名称、标签、稀有度等
3. 可选：添加卡牌图标

### 7.2 添加新NPC请求
1. 在GameConfig中添加新的NPCRequest
2. 设置需求文本和隐藏标签
3. 可选：添加NPC头像

### 7.3 自定义UI样式
- 修改颜色、字体、布局等
- 添加动画效果
- 自定义卡牌外观

### 7.4 集成真实AI服务
- 修改AIImageGenerator脚本
- 适配具体的API格式
- 添加错误处理和重试机制

## 8. 发布准备

### 8.1 构建设置
1. File > Build Settings
2. 选择目标平台
3. 添加场景到构建列表
4. 配置Player Settings

### 8.2 优化建议
- 压缩纹理资源
- 优化UI层级结构
- 减少不必要的组件
- 测试不同分辨率的适配

这个配置指南应该能帮助你完整地设置"魔法裁缝铺"游戏。如果遇到问题，请检查Console中的错误信息，或参考Unity官方文档。