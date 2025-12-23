# Pixel Bartender - 调酒模拟游戏

一个基于C# .NET 8的像素风格调酒模拟游戏，采用**智能体(Agent)架构**设计。玩家通过选择原料和手法，混合后摇晃调酒壶来生成饮品。

## 🎯 项目概述

### 核心特性

- ✅ **Agent架构**: 灵活的智能体系统，支持独立的原料、手法、调酒壶智能体
- ✅ **消息系统**: 智能体间通过消息队列进行通信
- ✅ **配置驱动**: JSON格式的配置文件支持快速扩展
- ✅ **WinForms GUI**: 完整的图形用户界面
- ✅ **单元测试**: 内置测试框架验证核心功能

### 技术栈

- **语言**: C# 12
- **框架**: .NET 8.0
- **GUI**: Windows Forms (.net8.0-windows)
- **配置**: JSON
- **设计模式**: Agent + Singleton + Message Queue

## 📁 项目结构

```
PixelBartenderGame/
├── src/
│   ├── Agents/           # 智能体实现
│   │   ├── IGameAgent.cs        # 智能体基础接口
│   │   ├── IngredientAgent.cs   # 原料智能体
│   │   ├── TechniqueAgent.cs    # 手法智能体
│   │   └── ShakerAgent.cs       # 调酒壶智能体
│   ├── Config/           # 配置类
│   │   └── Configs.cs          # 配置数据模型
│   ├── Core/             # 核心系统
│   │   ├── Types.cs            # 基础类型 (Vector2, GameColor, GameRectangle)
│   │   ├── AgentMessage.cs     # 消息系统
│   │   ├── AgentManager.cs     # 智能体管理器
│   │   ├── ConfigurationManager.cs # 配置管理器
│   │   ├── GameManager.cs      # 游戏管理器
│   │   └── DrinkRegistry.cs    # 配方匹配
│   ├── UI/               # 用户界面
│   │   ├── UIManager.cs        # UI逻辑管理器
│   │   └── MainWindow.cs       # WinForms主窗口
│   └── Tests/            # 测试
│       └── TestRunner.cs       # 测试运行器
├── assets/
│   └── config/           # 配置文件
│       ├── ingredients.json    # 原料配置
│       ├── techniques.json     # 手法配置
│       └── drinks.json         # 饮品配置
├── Program.cs            # 主入口
└── PixelBartenderGame.csproj
```

## 🏗️ 架构设计

### 1. 智能体系统 (IGameAgent)

所有游戏实体都实现 `IGameAgent` 接口：

```csharp
public interface IGameAgent
{
    string Id { get; }
    void Initialize();
    void Update(float deltaTime);
    void HandleMessage(AgentMessage message);
    bool CheckClick(Vector2 clickPosition);
    void SendMessage(string receiverId, AgentMessage message);
}
```

### 2. 消息系统

智能体通过消息队列进行通信：

```csharp
public enum MessageType
{
    AddIngredient,      // 添加原料
    AddTechnique,       // 添加手法
    StartShaking,       // 开始摇晃
    ShakeComplete,      // 摇晃完成
    ShowDrinkResult,    // 显示结果
    UpdateUI,           // 更新UI
    ResetGame           // 重置游戏
}
```

### 3. 核心Agent类型

#### IngredientAgent (原料智能体)
- 管理单个原料的交互
- 追踪添加数量 (0-10)
- 响应点击事件

#### TechniqueAgent (手法智能体)
- 管理调酒手法选择
- 支持单选/多选
- 视觉反馈 (选中状态)

#### ShakerAgent (调酒壶智能体)
- 核心协调器
- 收集原料和手法
- 执行配方匹配
- 管理摇晃动画 (5秒)

### 4. 配置系统

#### 原料配置 (ingredients.json)
```json
{
  "id": "adelhyde",
  "type": "Adelhyde",
  "displayName": "阿德海德",
  "colorHex": "#FF0000",
  "position": { "x": 150, "y": 200 }
}
```

#### 手法配置 (techniques.json)
```json
{
  "id": "shake",
  "type": "Shake",
  "displayName": "摇晃",
  "position": { "x": 500, "y": 450 }
}
```

#### 饮品配置 (drinks.json)
```json
{
  "id": "moonblast",
  "displayName": "月光冲击",
  "description": "闪耀着银色光芒的神秘饮品",
  "recipe": {
    "ingredients": { "Adelhyde": 2, "PowderedDelta": 1, "Karmotrine": 3 },
    "techniques": ["Shake"]
  },
  "isDefault": false
}
```

### 5. 配方匹配算法

`DrinkRegistry` 实现了智能的配方匹配：

```csharp
public static DrinkConfig MatchRecipe(
    Dictionary<IngredientType, int> ingredients,
    List<TechniqueType> techniques)
{
    // 检查每个配方是否匹配
    // 原料数量必须完全相同
    // 手法必须全部包含
    // 返回匹配的饮品或默认饮品
}
```

## 🎮 游戏流程

1. **初始化**: 加载配置、初始化智能体
2. **选择原料**: 点击原料按钮添加到调酒壶（最多10份/种）
3. **选择手法**: 点击手法按钮选择处理方式
4. **摇晃**: 点击调酒壶开始摇晃动画（5秒）
5. **结果**: 显示生成的饮品及描述
6. **重置**: 游戏重置为初始状态，可继续游玩

## 🚀 快速开始

### 系统要求

- .NET 8.0 SDK
- Windows (针对WinForms)
- 1GB RAM
- 100MB磁盘空间

### 编译

```bash
# 克隆或下载项目
cd PixelBartenderGame

# 恢复依赖并编译
dotnet build

# 发布Release版本
dotnet build -c Release
```

### 运行

```bash
# 调试模式运行
dotnet run

# 或直接运行编译后的exe
cd bin/Debug/net8.0-windows
PixelBartenderGame.exe

# Release模式
cd bin/Release/net8.0-windows
PixelBartenderGame.exe
```

## 🧪 测试

项目包含完整的单元测试：

```bash
# 运行内置测试
dotnet run
# 选择 "4. 运行单元测试"
```

或直接调用测试类：

```csharp
PixelBartenderGame.Tests.TestRunner.RunAllTests();
```

### 测试覆盖

- ✅ 配置管理器单例
- ✅ 智能体管理器单例
- ✅ 原料智能体功能
- ✅ 手法智能体功能
- ✅ 调酒壶功能
- ✅ 消息系统
- ✅ 游戏管理器初始化
- ✅ 配置加载完整性

## 📊 可用配置

### 原料 (5种)

| 名称 | 颜色 | 位置 |
|------|------|------|
| 阿德海德 | 红色 | (150, 200) |
| 布朗森提取物 | 黄色 | (650, 200) |
| 粉末三角 | 蓝色 | (150, 400) |
| 弗拉内吉德 | 绿色 | (650, 400) |
| 卡莫特林 | 青色 | (400, 500) |

### 手法 (3种)

| 名称 | 位置 |
|------|------|
| 加冰 | (300, 450) |
| 陈化 | (400, 450) |
| 摇晃 | (500, 450) |

### 饮品配方 (4种)

1. **月光冲击**: Adelhyde x2 + PowderedDelta x1 + Karmotrine x3 + 摇晃
2. **日出特调**: Adelhyde x1 + BronsonExtract x2 + Flanergide x1 + 加冰 + 摇晃
3. **深海遗迹**: BronsonExtract x3 + PowderedDelta x2 + 陈化
4. **未知混合物**: (默认饮品)

## 🔧 扩展配置

### 添加新原料

在 `assets/config/ingredients.json` 中添加：

```json
{
  "id": "new_ingredient",
  "type": "NewIngredient",
  "displayName": "新原料",
  "colorHex": "#ABCDEF",
  "position": { "x": 300, "y": 300 }
}
```

### 添加新手法

在 `assets/config/techniques.json` 中添加：

```json
{
  "id": "new_technique",
  "type": "NewTechnique",
  "displayName": "新手法",
  "position": { "x": 400, "y": 450 }
}
```

### 添加新饮品

在 `assets/config/drinks.json` 中添加：

```json
{
  "id": "new_drink",
  "displayName": "新饮品",
  "description": "饮品描述",
  "recipe": {
    "ingredients": {
      "Adelhyde": 1,
      "BronsonExtract": 1
    },
    "techniques": ["Shake"]
  },
  "isDefault": false
}
```

## 📝 代码示例

### 创建自定义Agent

```csharp
public class CustomAgent : IGameAgent
{
    public string Id { get; } = "custom";

    public void Initialize() { }
    public void Update(float deltaTime) { }
    public void HandleMessage(AgentMessage message) { }
    public bool CheckClick(Vector2 clickPosition) => false;
    
    public void SendMessage(string receiverId, AgentMessage message)
    {
        message.SenderId = Id;
        message.ReceiverId = receiverId;
        AgentManager.Instance.SendMessage(message);
    }
}

// 注册
var agent = new CustomAgent();
AgentManager.Instance.RegisterAgent(agent);
```

### 发送消息

```csharp
var message = new AgentMessage
{
    Type = AgentMessage.MessageType.AddIngredient,
    Data = IngredientType.Adelhyde,
    SenderId = "ingredient_1",
    ReceiverId = "shaker_main"
};
AgentManager.Instance.SendMessage(message);
AgentManager.Instance.ProcessMessages();
```

## 🎨 GUI特性

- **深色主题**: RGB(30,30,40) 背景
- **三面板布局**: 原料 | 调酒壶 | 手法
- **实时反馈**:
  - 原料按钮显示当前数量
  - 手法按钮选中时变绿
  - 进度条显示摇晃进度
  - 调酒壶动画
- **结果显示**: 生成的饮品名称和描述

## 🐛 已知限制

1. 仅支持Windows平台 (WinForms限制)
2. 无声音效果
3. 无贴图资源 (使用简单几何绘制)
4. 无联网/多人功能

## 🔐 设计原则

1. **松耦合**: 所有通信通过消息系统
2. **易扩展**: 配置驱动，无需修改代码
3. **可维护**: 清晰的责任分离
4. **可测试**: 完整的单元测试覆盖
5. **无状态**: 智能体相对独立

## 📄 许可证

MIT License

## 👤 作者

Pixel Bartender Development Team

---

**祝您调酒愉快！🍹**

