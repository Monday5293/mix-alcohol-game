1. # Pixel Bartender - Agent 架构设计文档

  ## 项目概述

  像素风格调酒模拟游戏，采用智能体（Agent）架构设计。玩家通过点击选择原料和手法，混合后摇动调酒壶生成饮品。架构强调松耦合、可扩展性和配置驱动。

  ## 技术栈选择

  - **游戏框架**: MonoGame (跨平台、轻量、适合像素游戏)
  - **编程语言**: C# (.NET 8)
  - **打包方式**: 单文件发布（PublishSingleFile）
  - **配置格式**: JSON
  - **设计模式**: 智能体模式 + 消息系统

  ## 架构总览

  ```
  TEXT1┌─────────────────────────────────────────────┐
  2│            AgentManager (协调中心)           │
  3├─────────────────────────────────────────────┤
  4│  ┌─────────┐  ┌─────────┐  ┌─────────┐     │
  5│  │ 原料Agent │  │ 手法Agent │  │ ShakerAgent│  │
  6│  └─────────┘  └─────────┘  └─────────┘     │
  7│       │            │              │         │
  8│  ┌─────────────────────────────────────┐    │
  9│  │         AgentMessage 系统            │    │
  10│  └─────────────────────────────────────┘    │
  11│                                              │
  12│  ┌─────────────────────────────────────┐    │
  13│  │      ConfigurationManager (配置)     │    │
  14│  └─────────────────────────────────────┘    │
  15│                                              │
  16│  ┌─────────────────────────────────────┐    │
  17│  │       DrinkRegistry (配方匹配)       │    │
  18│  └─────────────────────────────────────┘    │
  19└─────────────────────────────────────────────┘
  20
  ```

  ## 核心 Agent 定义

  ### 1. IGameAgent 接口 (所有智能体的基础)

  ```
  CSHARP1/// <summary>
  2/// 所有游戏智能体的基础接口
  3/// </summary>
  4public interface IGameAgent
  5{
  6    /// <summary>唯一标识符</summary>
  7    string Id { get; }
  8    
  9    /// <summary>初始化智能体</summary>
  10    void Initialize();
  11    
  12    /// <summary>每帧更新</summary>
  13    void Update(float deltaTime);
  14    
  15    /// <summary>处理收到的消息</summary>
  16    void HandleMessage(AgentMessage message);
  17    
  18    /// <summary>渲染智能体</summary>
  19    void Render();
  20    
  21    /// <summary>检查点击事件</summary>
  22    bool CheckClick(Vector2 clickPosition);
  23    
  24    /// <summary>发送消息</summary>
  25    void SendMessage(string receiverId, AgentMessage message);
  26}
  27
  ```

  ### 2. AgentMessage 消息系统

  ```
  CSHARP1/// <summary>
  2/// 智能体间通信的消息对象
  3/// </summary>
  4public class AgentMessage
  5{
  6    /// <summary>消息类型</summary>
  7    public enum MessageType
  8    {
  9        AddIngredient,      // 添加原料
  10        AddTechnique,       // 添加手法
  11        StartShaking,       // 开始摇晃
  12        ShakeComplete,      // 摇晃完成
  13        ShowDrinkResult,    // 显示饮品结果
  14        UpdateUI,           // 更新UI显示
  15        ResetGame           // 重置游戏
  16    }
  17    
  18    public MessageType Type { get; set; }
  19    public object Data { get; set; }
  20    public string SenderId { get; set; }
  21    public DateTime Timestamp { get; set; }
  22}
  23
  ```

  ### 3. AgentManager 智能体管理器

  ```
  CSHARP1/// <summary>
  2/// 管理所有智能体的生命周期和消息路由
  3/// </summary>
  4public class AgentManager
  5{
  6    private readonly Dictionary<string, IGameAgent> _agents = new();
  7    private readonly Queue<AgentMessage> _messageQueue = new();
  8    
  9    /// <summary>注册智能体</summary>
  10    public void RegisterAgent(IGameAgent agent)
  11    {
  12        _agents[agent.Id] = agent;
  13        agent.Initialize();
  14    }
  15    
  16    /// <summary>发送消息</summary>
  17    public void SendMessage(AgentMessage message)
  18    {
  19        _messageQueue.Enqueue(message);
  20    }
  21    
  22    /// <summary>处理所有待处理消息</summary>
  23    public void ProcessMessages()
  24    {
  25        while (_messageQueue.Count > 0)
  26        {
  27            var message = _messageQueue.Dequeue();
  28            if (_agents.TryGetValue(message.ReceiverId, out var receiver))
  29            {
  30                receiver.HandleMessage(message);
  31            }
  32        }
  33    }
  34    
  35    /// <summary>更新所有智能体</summary>
  36    public void UpdateAll(float deltaTime)
  37    {
  38        foreach (var agent in _agents.Values)
  39        {
  40            agent.Update(deltaTime);
  41        }
  42        ProcessMessages();
  43    }
  44    
  45    /// <summary>渲染所有智能体</summary>
  46    public void RenderAll()
  47    {
  48        foreach (var agent in _agents.Values)
  49        {
  50            agent.Render();
  51        }
  52    }
  53    
  54    /// <summary>处理点击事件</summary>
  55    public void HandleClick(Vector2 clickPosition)
  56    {
  57        foreach (var agent in _agents.Values)
  58        {
  59            if (agent.CheckClick(clickPosition))
  60            {
  61                break; // 只处理第一个被点击的智能体
  62            }
  63        }
  64    }
  65}
  66
  ```

  ### 4. IngredientAgent 原料智能体

  ```
  CSHARP1/// <summary>
  2/// 原料智能体 - 管理单个原料的交互和显示
  3/// </summary>
  4public class IngredientAgent : IGameAgent
  5{
  6    public string Id { get; }
  7    
  8    // 原料属性
  9    public IngredientType Type { get; }        // 原料类型
  10    public Color DisplayColor { get; }         // 显示颜色
  11    public Vector2 Position { get; set; }      // 屏幕位置
  12    public int MaxAmount { get; } = 10;        // 最大添加量
  13    public int CurrentAmount { get; private set; } // 当前添加量
  14    
  15    // UI元素
  16    private Rectangle[] _amountIndicators;     // 2x5的标记长方形
  17    private Texture2D _indicatorEmpty;         // 空心纹理
  18    private Texture2D _indicatorFilled;        // 实心纹理
  19    private Texture2D _ingredientTexture;      // 原料图片
  20    
  21    public void Initialize()
  22    {
  23        // 初始化标记长方形位置 (2行5列)
  24        _amountIndicators = new Rectangle[10];
  25        var startX = (int)Position.X - 50;
  26        var startY = (int)Position.Y + 40;
  27        
  28        for (int i = 0; i < 10; i++)
  29        {
  30            int row = i / 5;
  31            int col = i % 5;
  32            _amountIndicators[i] = new Rectangle(
  33                startX + col * 12,
  34                startY + row * 12,
  35                10, 10
  36            );
  37        }
  38        
  39        // 加载纹理
  40        _indicatorEmpty = LoadTexture("indicator_empty");
  41        _indicatorFilled = LoadTexture("indicator_filled");
  42        _ingredientTexture = LoadTexture($"ingredient_{Id}");
  43    }
  44    
  45    public bool CheckClick(Vector2 clickPosition)
  46    {
  47        // 检查是否点击了原料图标
  48        var ingredientBounds = new Rectangle(
  49            (int)Position.X - 20, (int)Position.Y - 20,
  50            40, 40
  51        );
  52        
  53        if (ingredientBounds.Contains(clickPosition))
  54        {
  55            OnClicked();
  56            return true;
  57        }
  58        return false;
  59    }
  60    
  61    private void OnClicked()
  62    {
  63        if (CurrentAmount < MaxAmount)
  64        {
  65            CurrentAmount++;
  66            
  67            // 发送添加原料消息给ShakerAgent
  68            SendMessage("shaker_main", new AgentMessage
  69            {
  70                Type = AgentMessage.MessageType.AddIngredient,
  71                Data = new { Type = this.Type, Amount = 1 },
  72                SenderId = this.Id
  73            });
  74            
  75            // 发送UI更新消息
  76            SendMessage("ui_manager", new AgentMessage
  77            {
  78                Type = AgentMessage.MessageType.UpdateUI,
  79                Data = new { 
  80                    AgentId = this.Id, 
  81                    IndicatorIndex = CurrentAmount - 1,
  82                    Filled = true 
  83                },
  84                SenderId = this.Id
  85            });
  86        }
  87    }
  88    
  89    public void Render()
  90    {
  91        // 绘制原料图标
  92        spriteBatch.Draw(_ingredientTexture, 
  93            new Rectangle((int)Position.X - 20, (int)Position.Y - 20, 40, 40), 
  94            Color.White);
  95        
  96        // 绘制标记长方形
  97        for (int i = 0; i < 10; i++)
  98        {
  99            var texture = i < CurrentAmount ? _indicatorFilled : _indicatorEmpty;
  100            spriteBatch.Draw(texture, _amountIndicators[i], Color.White);
  101        }
  102    }
  103    
  104    // 其他接口方法实现...
  105}
  106
  ```

  ### 5. TechniqueAgent 手法智能体

  ```
  CSHARP1/// <summary>
  2/// 手法智能体 - 管理调酒手法的选择
  3/// </summary>
  4public class TechniqueAgent : IGameAgent
  5{
  6    public string Id { get; }
  7    
  8    public TechniqueType Type { get; }        // 手法类型
  9    public string DisplayName { get; }        // 显示名称
  10    public Vector2 Position { get; set; }     // 屏幕位置
  11    public bool IsSelected { get; private set; } // 是否已选择
  12    
  13    public void OnClicked()
  14    {
  15        if (!IsSelected)
  16        {
  17            IsSelected = true;
  18            
  19            // 发送添加手法消息
  20            SendMessage("shaker_main", new AgentMessage
  21            {
  22                Type = AgentMessage.MessageType.AddTechnique,
  23                Data = this.Type,
  24                SenderId = this.Id
  25            });
  26        }
  27    }
  28    
  29    public void Render()
  30    {
  31        // 绘制手法按钮
  32        var color = IsSelected ? Color.LightGreen : Color.White;
  33        spriteBatch.Draw(_buttonTexture, 
  34            new Rectangle((int)Position.X - 30, (int)Position.Y - 15, 60, 30), 
  35            color);
  36        
  37        // 绘制手法名称
  38        spriteBatch.DrawString(_font, DisplayName, Position, Color.Black);
  39    }
  40}
  41
  ```

  ### 6. ShakerAgent 调酒壶智能体

  ```
  CSHARP1/// <summary>
  2/// 调酒壶智能体 - 游戏核心，协调调酒过程
  3/// </summary>
  4public class ShakerAgent : IGameAgent
  5{
  6    public string Id { get; } = "shaker_main";
  7    
  8    // 状态定义
  9    public enum ShakerState
  10    {
  11        Idle,           // 空闲
  12        Collecting,     // 收集原料中
  13        Shaking,        // 摇晃中
  14        Revealing       // 显示结果
  15    }
  16    
  17    public ShakerState CurrentState { get; private set; } = ShakerState.Idle;
  18    
  19    // 当前选择的原料和手法
  20    private Dictionary<IngredientType, int> _selectedIngredients = new();
  21    private List<TechniqueType> _selectedTechniques = new();
  22    
  23    // 动画相关
  24    private float _lidOpenTime = 0.3f;    // 盖子打开时间
  25    private float _shakeDuration = 0f;    // 摇晃总时长
  26    private float _shakeTimer = 0f;       // 摇晃计时器
  27    private bool _lidOpen = false;        // 盖子是否打开
  28    
  29    public void Initialize()
  30    {
  31        // 初始化原料字典
  32        foreach (IngredientType type in Enum.GetValues(typeof(IngredientType)))
  33        {
  34            _selectedIngredients[type] = 0;
  35        }
  36    }
  37    
  38    public void HandleMessage(AgentMessage message)
  39    {
  40        switch (message.Type)
  41        {
  42            case AgentMessage.MessageType.AddIngredient:
  43                HandleAddIngredient(message.Data);
  44                TriggerLidAnimation();
  45                break;
  46                
  47            case AgentMessage.MessageType.AddTechnique:
  48                HandleAddTechnique(message.Data);
  49                break;
  50                
  51            case AgentMessage.MessageType.StartShaking:
  52                StartShaking();
  53                break;
  54                
  55            case AgentMessage.MessageType.ResetGame:
  56                Reset();
  57                break;
  58        }
  59    }
  60    
  61    private void HandleAddIngredient(object data)
  62    {
  63        var ingredientData = (dynamic)data;
  64        var type = (IngredientType)ingredientData.Type;
  65        var amount = (int)ingredientData.Amount;
  66        
  67        if (_selectedIngredients[type] + amount <= 10)
  68        {
  69            _selectedIngredients[type] += amount;
  70        }
  71    }
  72    
  73    private void HandleAddTechnique(object data)
  74    {
  75        var technique = (TechniqueType)data;
  76        if (!_selectedTechniques.Contains(technique))
  77        {
  78            _selectedTechniques.Add(technique);
  79        }
  80    }
  81    
  82    public bool CheckClick(Vector2 clickPosition)
  83    {
  84        var shakerBounds = new Rectangle(400, 300, 80, 120);
  85        if (shakerBounds.Contains(clickPosition))
  86        {
  87            if (CurrentState == ShakerState.Collecting)
  88            {
  89                StartShaking();
  90                return true;
  91            }
  92        }
  93        return false;
  94    }
  95    
  96    private void StartShaking()
  97    {
  98        CurrentState = ShakerState.Shaking;
  99        _shakeDuration = Random.Shared.Next(4, 8); // 4-7秒
  100        _shakeTimer = 0f;
  101        
  102        // 发送摇晃开始消息
  103        SendMessage("ui_manager", new AgentMessage
  104        {
  105            Type = AgentMessage.MessageType.UpdateUI,
  106            Data = new { State = "Shaking" }
  107        });
  108    }
  109    
  110    public void Update(float deltaTime)
  111    {
  112        switch (CurrentState)
  113        {
  114            case ShakerState.Shaking:
  115                _shakeTimer += deltaTime;
  116                if (_shakeTimer >= _shakeDuration)
  117                {
  118                    CompleteShaking();
  119                }
  120                break;
  121                
  122            case ShakerState.Revealing:
  123                // 盖子动画
  124                if (_lidOpen)
  125                {
  126                    _lidOpenTime -= deltaTime;
  127                    if (_lidOpenTime <= 0)
  128                    {
  129                        _lidOpen = false;
  130                        ShowDrinkResult();
  131                    }
  132                }
  133                break;
  134        }
  135    }
  136    
  137    private void CompleteShaking()
  138    {
  139        CurrentState = ShakerState.Revealing;
  140        _lidOpen = true;
  141        _lidOpenTime = 0.3f;
  142    }
  143    
  144    private void ShowDrinkResult()
  145    {
  146        // 匹配配方
  147        var drink = DrinkRegistry.MatchRecipe(_selectedIngredients, _selectedTechniques);
  148        
  149        // 发送显示结果消息
  150        SendMessage("drink_result", new AgentMessage
  151        {
  152            Type = AgentMessage.MessageType.ShowDrinkResult,
  153            Data = drink
  154        });
  155    }
  156    
  157    private void TriggerLidAnimation()
  158    {
  159        _lidOpen = true;
  160        _lidOpenTime = 0.3f;
  161    }
  162    
  163    public void Render()
  164    {
  165        // 绘制调酒壶主体
  166        spriteBatch.Draw(_shakerTexture, new Rectangle(400, 300, 80, 120), Color.White);
  167        
  168        // 绘制盖子（根据动画状态）
  169        var lidPosition = _lidOpen ? 280 : 300;
  170        spriteBatch.Draw(_lidTexture, new Rectangle(410, lidPosition, 60, 20), Color.White);
  171        
  172        // 绘制摇晃动画
  173        if (CurrentState == ShakerState.Shaking)
  174        {
  175            float shakeOffset = (float)Math.Sin(_shakeTimer * 20) * 10;
  176            spriteBatch.Draw(_shakerTexture, 
  177                new Rectangle(400 + (int)shakeOffset, 300, 80, 120), 
  178                Color.White);
  179        }
  180    }
  181}
  182
  ```

  ### 7. DrinkResultAgent 饮品结果智能体

  ```
  CSHARP1/// <summary>
  2/// 饮品结果智能体 - 显示调酒结果
  3/// </summary>
  4public class DrinkResultAgent : IGameAgent
  5{
  6    public string Id { get; } = "drink_result";
  7    
  8    private DrinkConfig _currentDrink;
  9    private bool _isShowing = false;
  10    private Texture2D _drinkTexture;
  11    private Rectangle _windowRect;
  12    
  13    public void HandleMessage(AgentMessage message)
  14    {
  15        if (message.Type == AgentMessage.MessageType.ShowDrinkResult)
  16        {
  17            _currentDrink = (DrinkConfig)message.Data;
  18            _isShowing = true;
  19            
  20            // 加载饮品图片
  21            _drinkTexture = LoadTexture(_currentDrink.ImageUrl);
  22            
  23            // 设置显示窗口位置和大小
  24            _windowRect = new Rectangle(300, 200, 200, 250);
  25        }
  26    }
  27    
  28    public bool CheckClick(Vector2 clickPosition)
  29    {
  30        if (_isShowing && _windowRect.Contains(clickPosition))
  31        {
  32            // 点击结果窗口关闭它
  33            _isShowing = false;
  34            
  35            // 发送重置游戏消息
  36            SendMessage("agent_manager", new AgentMessage
  37            {
  38                Type = AgentMessage.MessageType.ResetGame
  39            });
  40            
  41            return true;
  42        }
  43        return false;
  44    }
  45    
  46    public void Render()
  47    {
  48        if (!_isShowing) return;
  49        
  50        // 绘制结果窗口背景
  51        spriteBatch.Draw(_windowBackground, _windowRect, Color.White);
  52        
  53        // 绘制饮品名称
  54        var titlePos = new Vector2(_windowRect.X + 20, _windowRect.Y + 20);
  55        spriteBatch.DrawString(_font, _currentDrink.Name, titlePos, Color.Black);
  56        
  57        // 绘制饮品图片
  58        var imageRect = new Rectangle(_windowRect.X + 50, _windowRect.Y + 50, 100, 100);
  59        spriteBatch.Draw(_drinkTexture, imageRect, Color.White);
  60        
  61        // 绘制饮品描述
  62        var descPos = new Vector2(_windowRect.X + 20, _windowRect.Y + 160);
  63        spriteBatch.DrawString(_smallFont, _currentDrink.Description, descPos, Color.Black);
  64    }
  65}
  66
  ```

  ## 配置系统

  ### 1. JSON 配置文件结构

  #### ingredients.json (原料配置)

  ```
  JSON1{
  2  "ingredients": [
  3    {
  4      "id": "adelhyde",
  5      "type": "Adelhyde",
  6      "displayName": "Adelhyde",
  7      "color": "#FF0000",
  8      "position": { "x": 150, "y": 200 },
  9      "imageUrl": "assets/ingredients/adelhyde.png",
  10      "maxAmount": 10
  11    },
  12    {
  13      "id": "bronson_extract",
  14      "type": "BronsonExtract", 
  15      "displayName": "Bronson Extract",
  16      "color": "#FFFF00",
  17      "position": { "x": 650, "y": 200 },
  18      "imageUrl": "assets/ingredients/bronson_extract.png",
  19      "maxAmount": 10
  20    },
  21    {
  22      "id": "powdered_delta",
  23      "type": "PowderedDelta",
  24      "displayName": "Powdered Delta", 
  25      "color": "#0000FF",
  26      "position": { "x": 150, "y": 400 },
  27      "imageUrl": "assets/ingredients/powdered_delta.png",
  28      "maxAmount": 10
  29    },
  30    {
  31      "id": "flanergide",
  32      "type": "Flanergide",
  33      "displayName": "Flanergide",
  34      "color": "#00FF00",
  35      "position": { "x": 650, "y": 400 },
  36      "imageUrl": "assets/ingredients/flanergide.png",
  37      "maxAmount": 10
  38    },
  39    {
  40      "id": "karmotrine",
  41      "type": "Karmotrine", 
  42      "displayName": "Karmotrine",
  43      "color": "#00FFFF",
  44      "position": { "x": 400, "y": 500 },
  45      "imageUrl": "assets/ingredients/karmotrine.png",
  46      "maxAmount": 10
  47    }
  48  ],
  49  "defaultImage": "assets/default_ingredient.png"
  50}
  51
  ```

  #### techniques.json (手法配置)

  ```
  JSON1{
  2  "techniques": [
  3    {
  4      "id": "add_ice",
  5      "type": "AddIce",
  6      "displayName": "加冰",
  7      "position": { "x": 300, "y": 450 },
  8      "imageUrl": "assets/techniques/add_ice.png",
  9      "canSelectMultiple": false
  10    },
  11    {
  12      "id": "aging",
  13      "type": "Aging", 
  14      "displayName": "陈化",
  15      "position": { "x": 400, "y": 450 },
  16      "imageUrl": "assets/techniques/aging.png",
  17      "canSelectMultiple": false
  18    },
  19    {
  20      "id": "shake",
  21      "type": "Shake",
  22      "displayName": "Shake",
  23      "position": { "x": 500, "y": 450 },
  24      "imageUrl": "assets/techniques/shake.png", 
  25      "canSelectMultiple": false
  26    }
  27  ],
  28  "defaultImage": "assets/default_technique.png"
  29}
  30
  ```

  #### drinks.json (饮品配置)

  ```
  JSON1{
  2  "drinks": [
  3    {
  4      "id": "moonblast",
  5      "name": "月光冲击",
  6      "description": "闪耀着银色光芒的神秘饮品",
  7      "recipe": {
  8        "ingredients": {
  9          "Adelhyde": 2,
  10          "PowderedDelta": 1,
  11          "Karmotrine": 3
  12        },
  13        "techniques": ["Shake"]
  14      },
  15      "imageUrl": "assets/drinks/moonblast.png"
  16    },
  17    {
  18      "id": "sunrise_special",
  19      "name": "日出特调", 
  20      "description": "如日出般绚烂的渐变色彩",
  21      "recipe": {
  22        "ingredients": {
  23          "Adelhyde": 1,
  24          "BronsonExtract": 2,
  25          "Flanergide": 1
  26        },
  27        "techniques": ["AddIce", "Shake"]
  28      },
  29      "imageUrl": "assets/drinks/sunrise_special.png"
  30    },
  31    // ... 其他8款饮品配方
  32    {
  33      "id": "default_drink",
  34      "name": "未知混合物",
  35      "description": "这杯饮品的效果未知...小心为上",
  36      "isDefault": true,
  37      "imageUrl": "assets/drinks/default_drink.png"
  38    }
  39  ],
  40  "defaultImage": "assets/default_drink.png"
  41}
  42
  ```

  ### 2. ConfigurationManager 配置管理器

  ```
  CSHARP1/// <summary>
  2/// 管理所有游戏配置的加载和访问
  3/// </summary>
  4public class ConfigurationManager
  5{
  6    public List<IngredientConfig> Ingredients { get; private set; }
  7    public List<TechniqueConfig> Techniques { get; private set; }
  8    public List<DrinkConfig> Drinks { get; private set; }
  9    
  10    public string DefaultIngredientImage { get; private set; }
  11    public string DefaultTechniqueImage { get; private set; }
  12    public string DefaultDrinkImage { get; private set; }
  13    
  14    /// <summary>加载所有配置</summary>
  15    public void LoadAllConfigurations()
  16    {
  17        Ingredients = LoadFromJson<List<IngredientConfig>>("config/ingredients.json");
  18        Techniques = LoadFromJson<List<TechniqueConfig>>("config/techniques.json");
  19        Drinks = LoadFromJson<List<DrinkConfig>>("config/drinks.json");
  20        
  21        // 加载默认图片配置
  22        var ingredientRoot = LoadFromJson<IngredientRoot>("config/ingredients.json");
  23        DefaultIngredientImage = ingredientRoot.DefaultImage;
  24        
  25        var techniqueRoot = LoadFromJson<TechniqueRoot>("config/techniques.json");
  26        DefaultTechniqueImage = techniqueRoot.DefaultImage;
  27        
  28        var drinkRoot = LoadFromJson<DrinkRoot>("config/drinks.json");
  29        DefaultDrinkImage = drinkRoot.DefaultImage;
  30    }
  31    
  32    /// <summary>动态添加新原料</summary>
  33    public void AddIngredient(IngredientConfig newIngredient)
  34    {
  35        Ingredients.Add(newIngredient);
  36        SaveToJson("config/ingredients.json", new { ingredients = Ingredients });
  37    }
  38    
  39    /// <summary>动态添加新手法</summary>
  40    public void AddTechnique(TechniqueConfig newTechnique)
  41    {
  42        Techniques.Add(newTechnique);
  43        SaveToJson("config/techniques.json", new { techniques = Techniques });
  44    }
  45    
  46    /// <summary>动态添加新饮品</summary>
  47    public void AddDrink(DrinkConfig newDrink)
  48    {
  49        Drinks.Add(newDrink);
  50        SaveToJson("config/drinks.json", new { drinks = Drinks });
  51    }
  52}
  53
  ```

  ## 配方匹配系统

  ### DrinkRegistry 饮品注册表

  ```
  CSHARP1/// <summary>
  2/// 管理饮品配方和匹配逻辑
  3/// </summary>
  4public static class DrinkRegistry
  5{
  6    private static readonly Dictionary<string, DrinkConfig> _recipes = new();
  7    private static DrinkConfig _defaultDrink;
  8    
  9    /// <summary>初始化注册表</summary>
  10    public static void Initialize(List<DrinkConfig> drinks)
  11    {
  12        foreach (var drink in drinks)
  13        {
  14            if (drink.IsDefault)
  15            {
  16                _defaultDrink = drink;
  17            }
  18            else
  19            {
  20                _recipes[drink.Id] = drink;
  21            }
  22        }
  23    }
  24    
  25    /// <summary>匹配配方生成饮品</summary>
  26    public static DrinkConfig MatchRecipe(
  27        Dictionary<IngredientType, int> ingredients,
  28        List<TechniqueType> techniques)
  29    {
  30        foreach (var drink in _recipes.Values)
  31        {
  32            if (IsRecipeMatch(drink, ingredients, techniques))
  33            {
  34                return drink;
  35            }
  36        }
  37        
  38        // 没有匹配的配方，返回默认饮品
  39        return _defaultDrink;
  40    }
  41    
  42    /// <summary>检查配方是否匹配</summary>
  43    private static bool IsRecipeMatch(
  44        DrinkConfig drink,
  45        Dictionary<IngredientType, int> ingredients,
  46        List<TechniqueType> techniques)
  47    {
  48        // 检查原料匹配
  49        foreach (var req in drink.Recipe.Ingredients)
  50        {
  51            if (!ingredients.ContainsKey(req.Key) || ingredients[req.Key] != req.Value)
  52            {
  53                return false;
  54            }
  55        }
  56        
  57        // 检查额外原料（不允许有配方之外的原料）
  58        foreach (var ing in ingredients)
  59        {
  60            if (ing.Value > 0 && !drink.Recipe.Ingredients.ContainsKey(ing.Key))
  61            {
  62                return false;
  63            }
  64        }
  65        
  66        // 检查手法匹配
  67        if (drink.Recipe.Techniques != null)
  68        {
  69            foreach (var tech in drink.Recipe.Techniques)
  70            {
  71                if (!techniques.Contains(tech))
  72                {
  73                    return false;
  74                }
  75            }
  76            
  77            // 不允许有配方之外的手法
  78            if (techniques.Count != drink.Recipe.Techniques.Count)
  79            {
  80                return false;
  81            }
  82        }
  83        
  84        return true;
  85    }
  86    
  87    /// <summary>注册新饮品配方</summary>
  88    public static void RegisterDrink(DrinkConfig drink)
  89    {
  90        if (drink.IsDefault)
  91        {
  92            _defaultDrink = drink;
  93        }
  94        else
  95        {
  96            _recipes[drink.Id] = drink;
  97        }
  98    }
  99}
  100
  ```

  ## 扩展接口

  ### 1. IIngredientProvider 原料提供者接口

  ```
  CSHARP1/// <summary>
  2/// 原料扩展接口 - 用于动态添加新原料
  3/// </summary>
  4public interface IIngredientProvider
  5{
  6    /// <summary>创建新原料配置</summary>
  7    IngredientConfig CreateIngredient(
  8        string id,
  9        string displayName,
  10        Color color,
  11        Vector2 position,
  12        string imageUrl = null);
  13    
  14    /// <summary>注册新原料到游戏系统</summary>
  15    void RegisterIngredient(IngredientConfig config);
  16    
  17    /// <summary>批量注册原料</summary>
  18    void RegisterIngredients(IEnumerable<IngredientConfig> configs);
  19}
  20
  ```

  ### 2. IDrinkRecipeProvider 饮品配方提供者接口

  ```
  CSHARP1/// <summary>
  2/// 饮品配方扩展接口 - 用于动态添加新饮品
  3/// </summary>
  4public interface IDrinkRecipeProvider
  5{
  6    /// <summary>创建新饮品配置</summary>
  7    DrinkConfig CreateDrink(
  8        string id,
  9        string name,
  10        string description,
  11        Dictionary<IngredientType, int> ingredients,
  12        List<TechniqueType> techniques = null,
  13        string imageUrl = null,
  14        bool isDefault = false);
  15    
  16    /// <summary>注册新饮品到配方系统</summary>
  17    void RegisterDrink(DrinkConfig drink);
  18    
  19    /// <summary>批量注册饮品</summary>
  20    void RegisterDrinks(IEnumerable<DrinkConfig> drinks);
  21}
  22
  ```

  ### 3. ITechniqueProvider 手法提供者接口

  ```
  CSHARP1/// <summary>
  2/// 手法扩展接口 - 用于动态添加新手法
  3/// </summary>
  4public interface ITechniqueProvider
  5{
  6    /// <summary>创建新手法配置</summary>
  7    TechniqueConfig CreateTechnique(
  8        string id,
  9        string displayName,
  10        Vector2 position,
  11        string imageUrl = null,
  12        bool canSelectMultiple = false);
  13    
  14    /// <summary>注册新手法到游戏系统</summary>
  15    void RegisterTechnique(TechniqueConfig config);
  16    
  17    /// <summary>批量注册手法</summary>
  18    void RegisterTechniques(IEnumerable<TechniqueConfig> configs);
  19}
  20
  ```

  ### 4. 扩展使用示例

  ```
  CSHARP1// 示例：如何添加新原料
  2public class CustomIngredientProvider : IIngredientProvider
  3{
  4    private readonly ConfigurationManager _configManager;
  5    private readonly AgentManager _agentManager;
  6    
  7    public void AddNewIngredient()
  8    {
  9        // 创建新原料配置
  10        var newIngredient = CreateIngredient(
  11            id: "magic_dust",
  12            displayName: "魔法粉末",
  13            color: Color.Purple,
  14            position: new Vector2(250, 350),
  15            imageUrl: "assets/custom/magic_dust.png"
  16        );
  17        
  18        // 注册到配置系统
  19        RegisterIngredient(newIngredient);
  20        
  21        // 创建对应的智能体
  22        var agent = new IngredientAgent(newIngredient);
  23        _agentManager.RegisterAgent(agent);
  24    }
  25}
  26
  27// 示例：如何添加新饮品
  28public class CustomDrinkProvider : IDrinkRecipeProvider
  29{
  30    public void AddNewDrink()
  31    {
  32        var newDrink = CreateDrink(
  33            id: "starlight_cocktail",
  34            name: "星光鸡尾酒",
  35            description: "闪烁着星光的梦幻饮品",
  36            ingredients: new Dictionary<IngredientType, int>
  37            {
  38                { IngredientType.Adelhyde, 2 },
  39                { IngredientType.PowderedDelta, 1 },
  40                { IngredientType.Karmotrine, 2 }
  41            },
  42            techniques: new List<TechniqueType> { TechniqueType.Shake },
  43            imageUrl: "assets/custom/starlight.png"
  44        );
  45        
  46        RegisterDrink(newDrink);
  47    }
  48}
  49
  ```

  ## 游戏流程

  ### 1. 初始化阶段

  ```
  CSHARP1public class GameManager : Game
  2{
  3    private AgentManager _agentManager;
  4    private ConfigurationManager _configManager;
  5    
  6    protected override void Initialize()
  7    {
  8        // 1. 加载配置
  9        _configManager = new ConfigurationManager();
  10        _configManager.LoadAllConfigurations();
  11        
  12        // 2. 初始化配方系统
  13        DrinkRegistry.Initialize(_configManager.Drinks);
  14        
  15        // 3. 创建智能体管理器
  16        _agentManager = new AgentManager();
  17        
  18        // 4. 创建原料智能体
  19        foreach (var config in _configManager.Ingredients)
  20        {
  21            var agent = new IngredientAgent(config);
  22            _agentManager.RegisterAgent(agent);
  23        }
  24        
  25        // 5. 创建手法智能体
  26        foreach (var config in _configManager.Techniques)
  27        {
  28            var agent = new TechniqueAgent(config);
  29            _agentManager.RegisterAgent(agent);
  30        }
  31        
  32        // 6. 创建核心智能体
  33        _agentManager.RegisterAgent(new ShakerAgent());
  34        _agentManager.RegisterAgent(new DrinkResultAgent());
  35        
  36        base.Initialize();
  37    }
  38    
  39    protected override void Update(GameTime gameTime)
  40    {
  41        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
  42        
  43        // 更新所有智能体
  44        _agentManager.UpdateAll(deltaTime);
  45        
  46        base.Update(gameTime);
  47    }
  48    
  49    protected override void Draw(GameTime gameTime)
  50    {
  51        GraphicsDevice.Clear(Color.CornflowerBlue);
  52        
  53        spriteBatch.Begin();
  54        
  55        // 渲染所有智能体
  56        _agentManager.RenderAll();
  57        
  58        spriteBatch.End();
  59        
  60        base.Draw(gameTime);
  61    }
  62}
  63
  ```

  ### 2. 玩家交互流程

  ```
  TEXT11. 点击原料
  2   ↓
  32. IngredientAgent 处理点击
  4   ↓
  53. 发送 AddIngredient 消息给 ShakerAgent
  6   ↓
  74. ShakerAgent 更新原料计数，触发盖子动画
  8   ↓
  95. UI 更新原料标记（空心→实心）
  10   ↓
  116. 重复步骤1-5，最多添加10份每种原料
  12   ↓
  137. 点击手法按钮
  14   ↓
  158. TechniqueAgent 处理点击，标记为已选择
  16   ↓
  179. 发送 AddTechnique 消息给 ShakerAgent
  18   ↓
  1910. 所有选择完成后，点击调酒壶
  20   ↓
  2111. ShakerAgent 开始摇晃（4-7秒随机时间）
  22   ↓
  2312. 摇晃完成后，匹配配方
  24   ↓
  2513. 显示饮品结果窗口
  26   ↓
  2714. 点击结果窗口，重置游戏
  28
  ```

  ## 屏幕布局

  ```
  TEXT1┌─────────────────────────────────────────────┐
  2│                                             │
  3│   Adelhyde(红)           Bronson Extract(黄) │
  4│   [图标]                   [图标]            │
  5│   ▢▢▢▢▢                    ▢▢▢▢▢           │
  6│   ▢▢▢▢▢                    ▢▢▢▢▢           │
  7│                                             │
  8│        [调酒壶] - 正中间                     │
  9│          ███                                │
  10│         █   █                               │
  11│         █   █                               │
  12│          ███                                │
  13│                                             │
  14│   Powdered Delta(蓝)    Flanergide(绿)      │
  15│      [图标]                 [图标]          │
  16│      ▢▢▢▢▢                 ▢▢▢▢▢          │
  17│      ▢▢▢▢▢                 ▢▢▢▢▢          │
  18│                                             │
  19│       加冰   陈化   Shake                   │
  20│      [按钮] [按钮] [按钮]                   │
  21│                                             │
  22│          Karmotrine(青)                     │
  23│             [图标]                          │
  24│             ▢▢▢▢▢                          │
  25│             ▢▢▢▢▢                          │
  26│                                             │
  27└─────────────────────────────────────────────┘
  28
  29坐标参考 (800x600 窗口):
  30- 原料位置: 
  31  左: (150, 200), (150, 400)
  32  右: (650, 200), (650, 400)  
  33  下: (400, 500)
  34- 手法位置: (300, 450), (400, 450), (500, 450)
  35- 调酒壶: (400, 300)
  36- 原料标记: 每个原料图标下方2x5网格
  37
  ```

  ## 构建与运行

  ### 1. 环境要求

  - .NET 8 SDK
  - MonoGame 3.8.1
  - 文本编辑器（VS Code / Visual Studio / Rider）

  ### 2. 项目创建

  ```
  BASH1# 安装 MonoGame 模板
  2dotnet new install MonoGame.Templates.CSharp
  3
  4# 创建新项目
  5dotnet new mgdesktopgl -n PixelBartender
  6
  7# 添加必要 NuGet 包
  8cd PixelBartender
  9dotnet add package Newtonsoft.Json
  10
  ```

  ### 3. 配置文件

  将 `ingredients.json`, `techniques.json`, `drinks.json` 放置到 `Content/config/` 目录

  ### 4. 构建与发布

  ```
  BASH1# 调试运行
  2dotnet run
  3
  4# 发布单文件版本 (Windows)
  5dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
  6
  7# 发布单文件版本 (macOS)
  8dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true
  9
  10# 发布单文件版本 (Linux)
  11dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
  12
  ```

  ### 5. 运行游戏

  - 调试模式: 双击 `PixelBartender.exe` (在 `bin/Debug/net8.0` 目录)
  - 发布模式: 双击 `PixelBartender` (在 `bin/Release/net8.0/[runtime]/publish` 目录)

