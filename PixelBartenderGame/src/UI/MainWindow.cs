using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PixelBartenderGame.Agents;
using PixelBartenderGame.Config;
using PixelBartenderGame.Core;
using DrawingColor = System.Drawing.Color;

namespace PixelBartenderGame.UI
{
    public partial class MainWindow : Form
    {
        private GameManager _gameManager;
        private UIManager _uiManager;
        private Label _statusLabel;
        private ProgressBar _shakeProgress;
        private PictureBox _shakerPicture;
        private Button _shakeButton;
        private Label _resultLabel;
        private System.Windows.Forms.Timer _updateTimer;
        private Dictionary<string, Button> _ingredientButtons = new();
        private Dictionary<string, Button> _techniqueButtons = new();

        public MainWindow()
        {
            _gameManager = new GameManager();
            _gameManager.Initialize();
            _uiManager = new UIManager(_gameManager);

            InitializeComponent();
            InitializeUI();
            
            _updateTimer = new System.Windows.Forms.Timer();
            _updateTimer.Interval = 50;
            _updateTimer.Tick += UpdateTimer_Tick;
            _updateTimer.Start();
        }

        private void InitializeComponent()
        {
            this.Text = "Pixel Bartender - 调酒模拟器 🍹";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = DrawingColor.FromArgb(30, 30, 40);
            this.ForeColor = DrawingColor.White;
            this.Font = new Font("Microsoft YaHei", 10);
        }

        private void InitializeUI()
        {
            // 创建上方原料面板（左右两个）
            var topIngredientsPanel = CreateTopIngredientsPanel();
            
            // 创建中央调酒壶面板
            var shakerPanel = CreateShakerPanel();
            
            // 创建下方手法和原料的面板
            var bottomPanel = CreateBottomPanel();

            // 添加到窗口
            this.Controls.Add(topIngredientsPanel);
            this.Controls.Add(shakerPanel);
            this.Controls.Add(bottomPanel);
        }

        /// <summary>创建上方原料面板 - 左右两个原料</summary>
        private Panel CreateTopIngredientsPanel()
        {
            var mainPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1200, 250),
                BackColor = DrawingColor.FromArgb(30, 30, 40),
                BorderStyle = BorderStyle.FixedSingle
            };

            // 左侧原料面板
            var leftPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(580, 230),
                BackColor = DrawingColor.FromArgb(40, 40, 60),
                BorderStyle = BorderStyle.FixedSingle
            };

            var leftTitle = new Label
            {
                Text = "原料 - 左侧 (Ingredients - Left)",
                Location = new Point(10, 10),
                Size = new Size(560, 25),
                ForeColor = DrawingColor.Cyan,
                Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            leftPanel.Controls.Add(leftTitle);

            // 添加左侧原料（第一、第二个）
            if (_gameManager.ConfigManager.Ingredients.Count > 0)
            {
                var ingredient = _gameManager.ConfigManager.Ingredients[0];
                var btn = new Button
                {
                    Text = $"{ingredient.DisplayName} (0/10)",
                    Location = new Point(20, 45),
                    Size = new Size(540, 40),
                    BackColor = DrawingColor.FromArgb(70, 70, 100),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 10),
                    Tag = ingredient
                };
                btn.Click += (s, e) => IngredientButton_Click(btn, ingredient);
                leftPanel.Controls.Add(btn);
            }

            if (_gameManager.ConfigManager.Ingredients.Count > 1)
            {
                var ingredient = _gameManager.ConfigManager.Ingredients[1];
                var btn = new Button
                {
                    Text = $"{ingredient.DisplayName} (0/10)",
                    Location = new Point(20, 95),
                    Size = new Size(540, 40),
                    BackColor = DrawingColor.FromArgb(70, 70, 100),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 10),
                    Tag = ingredient
                };
                btn.Click += (s, e) => IngredientButton_Click(btn, ingredient);
                leftPanel.Controls.Add(btn);
            }

            if (_gameManager.ConfigManager.Ingredients.Count > 2)
            {
                var ingredient = _gameManager.ConfigManager.Ingredients[2];
                var btn = new Button
                {
                    Text = $"{ingredient.DisplayName} (0/10)",
                    Location = new Point(20, 145),
                    Size = new Size(540, 40),
                    BackColor = DrawingColor.FromArgb(70, 70, 100),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 10),
                    Tag = ingredient
                };
                btn.Click += (s, e) => IngredientButton_Click(btn, ingredient);
                leftPanel.Controls.Add(btn);
            }

            mainPanel.Controls.Add(leftPanel);

            // 右侧原料面板
            var rightPanel = new Panel
            {
                Location = new Point(610, 10),
                Size = new Size(580, 230),
                BackColor = DrawingColor.FromArgb(40, 40, 60),
                BorderStyle = BorderStyle.FixedSingle
            };

            var rightTitle = new Label
            {
                Text = "原料 - 右侧 (Ingredients - Right)",
                Location = new Point(10, 10),
                Size = new Size(560, 25),
                ForeColor = DrawingColor.Cyan,
                Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            rightPanel.Controls.Add(rightTitle);

            // 添加右侧原料（第三、第四个）
            if (_gameManager.ConfigManager.Ingredients.Count > 3)
            {
                var ingredient = _gameManager.ConfigManager.Ingredients[3];
                var btn = new Button
                {
                    Text = $"{ingredient.DisplayName} (0/10)",
                    Location = new Point(20, 45),
                    Size = new Size(540, 40),
                    BackColor = DrawingColor.FromArgb(70, 70, 100),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 10),
                    Tag = ingredient
                };
                btn.Click += (s, e) => IngredientButton_Click(btn, ingredient);
                rightPanel.Controls.Add(btn);
            }

            if (_gameManager.ConfigManager.Ingredients.Count > 4)
            {
                var ingredient = _gameManager.ConfigManager.Ingredients[4];
                var btn = new Button
                {
                    Text = $"{ingredient.DisplayName} (0/10)",
                    Location = new Point(20, 95),
                    Size = new Size(540, 40),
                    BackColor = DrawingColor.FromArgb(70, 70, 100),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 10),
                    Tag = ingredient
                };
                btn.Click += (s, e) => IngredientButton_Click(btn, ingredient);
                rightPanel.Controls.Add(btn);
            }

            mainPanel.Controls.Add(rightPanel);

            return mainPanel;
        }

        /// <summary>创建下方面板 - 手法和底部原料</summary>
        private Panel CreateBottomPanel()
        {
            var mainPanel = new Panel
            {
                Location = new Point(0, 550),
                Size = new Size(1200, 250),
                BackColor = DrawingColor.FromArgb(30, 30, 40),
                BorderStyle = BorderStyle.FixedSingle
            };

            // 左侧手法面板
            var techniquesPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(560, 230),
                BackColor = DrawingColor.FromArgb(40, 40, 60),
                BorderStyle = BorderStyle.FixedSingle
            };

            var techTitle = new Label
            {
                Text = "手法 (Techniques)",
                Location = new Point(10, 10),
                Size = new Size(540, 25),
                ForeColor = DrawingColor.Cyan,
                Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            techniquesPanel.Controls.Add(techTitle);

            // 添加手法按钮
            int yPos = 45;
            foreach (var technique in _gameManager.ConfigManager.Techniques)
            {
                var btn = new Button
                {
                    Text = $"{technique.DisplayName}",
                    Location = new Point(20, yPos),
                    Size = new Size(520, 40),
                    BackColor = DrawingColor.FromArgb(70, 70, 100),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 10),
                    Tag = technique
                };
                btn.Click += (s, e) => TechniqueButton_Click(btn, technique);
                techniquesPanel.Controls.Add(btn);
                yPos += 50;
            }

            mainPanel.Controls.Add(techniquesPanel);

            // 右侧底部原料面板
            var bottomIngredientsPanel = new Panel
            {
                Location = new Point(610, 10),
                Size = new Size(580, 230),
                BackColor = DrawingColor.FromArgb(40, 40, 60),
                BorderStyle = BorderStyle.FixedSingle
            };

            var bottomIngTitle = new Label
            {
                Text = "原料 - 底部 (Ingredients - Bottom)",
                Location = new Point(10, 10),
                Size = new Size(560, 25),
                ForeColor = DrawingColor.Cyan,
                Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            bottomIngredientsPanel.Controls.Add(bottomIngTitle);

            // 添加底部原料（如果有第5个）
            if (_gameManager.ConfigManager.Ingredients.Count > 4)
            {
                // 显示第5个原料的详细信息或额外按钮
                var ingredient = _gameManager.ConfigManager.Ingredients[4];
                var btn = new Button
                {
                    Text = $"{ingredient.DisplayName} (0/10)",
                    Location = new Point(20, 70),
                    Size = new Size(540, 50),
                    BackColor = DrawingColor.FromArgb(100, 100, 150),
                    ForeColor = DrawingColor.White,
                    Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                    Tag = ingredient
                };
                btn.Click += (s, e) => IngredientButton_Click(btn, ingredient);
                bottomIngredientsPanel.Controls.Add(btn);
            }

            // 添加提示标签
            var tipLabel = new Label
            {
                Text = "💡 提示：选择原料和手法，然后摇晃调酒壶以调出酒！",
                Location = new Point(20, 140),
                Size = new Size(540, 80),
                ForeColor = DrawingColor.Yellow,
                Font = new Font("Microsoft YaHei", 10),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };
            bottomIngredientsPanel.Controls.Add(tipLabel);

            mainPanel.Controls.Add(bottomIngredientsPanel);

            return mainPanel;
        }

        private Panel CreateShakerPanel()
        {
            var panel = new Panel
            {
                Location = new Point(0, 250),
                Size = new Size(1200, 300),
                BackColor = DrawingColor.FromArgb(40, 40, 60),
                BorderStyle = BorderStyle.FixedSingle
            };

            // 标题
            var title = new Label
            {
                Text = "调酒壶 (Shaker) - 点击下方按钮开始摇晃",
                Location = new Point(10, 10),
                Size = new Size(1180, 30),
                ForeColor = DrawingColor.Cyan,
                Font = new Font("Microsoft YaHei", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(title);

            // 调酒壶显示（左侧）
            _shakerPicture = new PictureBox
            {
                Location = new Point(150, 50),
                Size = new Size(200, 220),
                BackColor = DrawingColor.FromArgb(100, 150, 200),
                BorderStyle = BorderStyle.FixedSingle
            };
            _shakerPicture.Paint += ShakerPicture_Paint;
            panel.Controls.Add(_shakerPicture);

            // 右侧信息面板
            var infoPanel = new Panel
            {
                Location = new Point(400, 50),
                Size = new Size(750, 220),
                BackColor = DrawingColor.FromArgb(30, 30, 40),
                BorderStyle = BorderStyle.FixedSingle
            };

            // 状态标签
            _statusLabel = new Label
            {
                Text = "准备就绪",
                Location = new Point(10, 10),
                Size = new Size(730, 30),
                ForeColor = DrawingColor.LimeGreen,
                Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            infoPanel.Controls.Add(_statusLabel);

            // 进度条
            _shakeProgress = new ProgressBar
            {
                Location = new Point(10, 50),
                Size = new Size(730, 30),
                Style = ProgressBarStyle.Continuous
            };
            infoPanel.Controls.Add(_shakeProgress);

            // 摇晃按钮
            _shakeButton = new Button
            {
                Text = "开始摇晃 (Start Shaking)",
                Location = new Point(175, 95),
                Size = new Size(400, 50),
                BackColor = DrawingColor.FromArgb(150, 50, 50),
                ForeColor = DrawingColor.White,
                Font = new Font("Microsoft YaHei", 12, FontStyle.Bold),
                Enabled = false
            };
            _shakeButton.Click += ShakeButton_Click;
            infoPanel.Controls.Add(_shakeButton);

            // 结果标签（隐藏，仅用于调试）
            _resultLabel = new Label
            {
                Text = "等待摇晃...",
                Location = new Point(10, 155),
                Size = new Size(730, 55),
                ForeColor = DrawingColor.Yellow,
                Font = new Font("Microsoft YaHei", 9),
                TextAlign = ContentAlignment.TopCenter,
                AutoSize = false,
                Visible = false
            };
            infoPanel.Controls.Add(_resultLabel);

            panel.Controls.Add(infoPanel);

            return panel;
        }

        private void IngredientButton_Click(Button btn, IngredientConfig ingredient)
        {
            // 查找对应的智能体
            var agents = _gameManager.AgentManager.GetAll()
                .OfType<IngredientAgent>()
                .ToList();

            var agent = agents.FirstOrDefault(a => 
                a.Id == $"ingredient_{ingredient.Id}");

            if (agent != null && agent.CurrentAmount < 10)
            {
                agent.AddAmount();
                btn.Text = $"{ingredient.DisplayName} ({agent.CurrentAmount}/10)";
                
                // 发送消息给调酒壶
                var msg = new AgentMessage
                {
                    Type = AgentMessage.MessageType.AddIngredient,
                    Data = agent.Type,
                    SenderId = agent.Id,
                    ReceiverId = "shaker_main"
                };
                _gameManager.AgentManager.SendMessage(msg);
                _gameManager.AgentManager.ProcessMessages();

                _shakeButton.Enabled = true;
                UpdateUI();
            }
        }

        private void TechniqueButton_Click(Button btn, TechniqueConfig technique)
        {
            var agents = _gameManager.AgentManager.GetAll()
                .OfType<TechniqueAgent>()
                .ToList();

            var agent = agents.FirstOrDefault(a => 
                a.Id == $"technique_{technique.Id}");

            if (agent != null && !agent.IsSelected)
            {
                agent.Select();
                btn.BackColor = DrawingColor.FromArgb(100, 150, 50);
                
                var msg = new AgentMessage
                {
                    Type = AgentMessage.MessageType.AddTechnique,
                    Data = agent.Type,
                    SenderId = agent.Id,
                    ReceiverId = "shaker_main"
                };
                _gameManager.AgentManager.SendMessage(msg);
                _gameManager.AgentManager.ProcessMessages();

                UpdateUI();
            }
        }

        private void ShakeButton_Click(object sender, EventArgs e)
        {
            var shaker = _gameManager.ShakerAgent;
            if (!shaker.IsShaking)
            {
                var msg = new AgentMessage
                {
                    Type = AgentMessage.MessageType.StartShaking,
                    ReceiverId = "shaker_main"
                };
                _gameManager.AgentManager.SendMessage(msg);
                _gameManager.AgentManager.ProcessMessages();

                _shakeButton.Enabled = false;
                _statusLabel.Text = "正在摇晃...";
                _statusLabel.ForeColor = DrawingColor.Orange;
            }
        }

        private void ShakerPicture_Paint(object sender, PaintEventArgs e)
        {
            DrawShaker(e.Graphics);
        }

        private void DrawShaker(System.Drawing.Graphics g)
        {
            // 绘制调酒壶
            var brush = new SolidBrush(DrawingColor.FromArgb(150, 200, 255));
            var pen = new Pen(DrawingColor.White, 2);

            // 壶身
            g.FillRectangle(brush, 40, 60, 120, 140);
            g.DrawRectangle(pen, 40, 60, 120, 140);

            // 壶盖
            g.FillEllipse(brush, 55, 30, 90, 35);
            g.DrawEllipse(pen, 55, 30, 90, 35);

            // 把手
            g.DrawLine(pen, 160, 80, 180, 120);
            g.DrawLine(pen, 180, 120, 160, 160);

            // 如果正在摇晃，绘制动画
            var shaker = _gameManager.ShakerAgent;
            if (shaker.IsShaking)
            {
                var offset = (int)(Math.Sin(shaker.ShakeProgress * Math.PI * 4) * 15);
                g.TranslateTransform(offset, 0);
                g.FillRectangle(brush, 40, 60, 120, 140);
                g.DrawRectangle(pen, 40, 60, 120, 140);
            }

            // 文字
            g.DrawString("摇晃壶", new Font("Microsoft YaHei", 10), System.Drawing.Brushes.White, 55, 130);
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            _gameManager.Update(0.05f);
            UpdateUI();

            var shaker = _gameManager.ShakerAgent;
            if (shaker.IsShaking)
            {
                _shakeProgress.Value = (int)(shaker.ShakeProgress * 100);
                _statusLabel.Text = $"摇晃中... {(int)(shaker.ShakeProgress * 100)}%";
                _statusLabel.ForeColor = DrawingColor.Orange;
                _shakerPicture.Invalidate();
            }
            else if (_shakeProgress.Value > 0)
            {
                _shakeProgress.Value = 0;
                _statusLabel.Text = "摇晃完成！";
                _statusLabel.ForeColor = DrawingColor.Gold;
                _shakeButton.Enabled = true;

                // 显示结果窗口
                var result = DrinkRegistry.MatchRecipe(
                    shaker.SelectedIngredients,
                    shaker.SelectedTechniques
                );
                if (result != null)
                {
                    var resultWindow = new DrinkResultWindow(result);
                    resultWindow.ShowDialog();

                    // 重置游戏
                    ResetGame();
                }
            }
        }

        private void UpdateUI()
        {
            _shakerPicture.Invalidate();
        }

        private void ResetGame()
        {
            // 重置游戏状态
            _gameManager.Reset();
            _gameManager.AgentManager.Clear();
            _gameManager.Initialize();

            // 清空并重新创建UI
            this.Controls.Clear();
            InitializeUI();
            
            _updateTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _updateTimer?.Stop();
            _updateTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

