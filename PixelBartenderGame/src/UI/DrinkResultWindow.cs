using System;
using System.Drawing;
using System.Windows.Forms;
using PixelBartenderGame.Config;
using DrawingColor = System.Drawing.Color;

namespace PixelBartenderGame.UI
{
    public class DrinkResultWindow : Form
    {
        private Label _nameLabel;
        private Label _descriptionLabel;
        private Button _okButton;
        private PictureBox _drinkImage;

        public DrinkResultWindow(DrinkConfig drink)
        {
            InitializeComponent();
            DisplayDrink(drink);
        }

        private void InitializeComponent()
        {
            this.Text = "🍹 调酒结果";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = DrawingColor.FromArgb(30, 30, 40);
            this.ForeColor = DrawingColor.White;
            this.Font = new Font("Microsoft YaHei", 11);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            // 饮品图片
            _drinkImage = new PictureBox
            {
                Location = new Point(100, 20),
                Size = new Size(200, 200),
                BackColor = DrawingColor.FromArgb(70, 70, 100),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            this.Controls.Add(_drinkImage);

            // 饮品名称
            _nameLabel = new Label
            {
                Location = new Point(20, 230),
                Size = new Size(360, 50),
                ForeColor = DrawingColor.Gold,
                Font = new Font("Microsoft YaHei", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.TopCenter,
                AutoSize = false
            };
            this.Controls.Add(_nameLabel);

            // 饮品描述
            _descriptionLabel = new Label
            {
                Location = new Point(20, 290),
                Size = new Size(360, 120),
                ForeColor = DrawingColor.LimeGreen,
                Font = new Font("Microsoft YaHei", 10),
                TextAlign = ContentAlignment.TopCenter,
                AutoSize = false
            };
            this.Controls.Add(_descriptionLabel);

            // 确定按钮
            _okButton = new Button
            {
                Text = "开始新游戏 (Continue)",
                Location = new Point(100, 420),
                Size = new Size(200, 40),
                BackColor = DrawingColor.FromArgb(100, 150, 50),
                ForeColor = DrawingColor.White,
                Font = new Font("Microsoft YaHei", 11, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            _okButton.Click += (s, e) => this.Close();
            this.Controls.Add(_okButton);
        }

        private void DisplayDrink(DrinkConfig drink)
        {
            _nameLabel.Text = drink.DisplayName;
            _descriptionLabel.Text = drink.Description;

            // 显示简单的彩色矩形作为饮品图片
            var bitmap = new Bitmap(100, 150);
            using (var g = Graphics.FromImage(bitmap))
            {
                // 解析颜色（这里简化处理，使用固定颜色）
                var color = GetDrinkColor(drink.Id);
                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, 10, 10, 80, 80);
                    g.FillRectangle(brush, 15, 90, 70, 60);
                }
            }
            _drinkImage.Image = bitmap;
        }

        private DrawingColor GetDrinkColor(string drinkId)
        {
            // 根据饮品ID返回对应的颜色
            return drinkId switch
            {
                "moonblast" => DrawingColor.FromArgb(100, 150, 200),          // 蓝色
                "sunrise_special" => DrawingColor.FromArgb(255, 150, 50),     // 橙色
                "deep_sea" => DrawingColor.FromArgb(0, 50, 100),              // 深蓝色
                _ => DrawingColor.FromArgb(150, 150, 150)                     // 灰色
            };
        }
    }
}
