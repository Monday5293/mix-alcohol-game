using System.Collections.Generic;
using PixelBartenderGame.Core;
using GameColorType = PixelBartenderGame.Core.GameColor;

namespace PixelBartenderGame.Config
{
    /// <summary>原料配置</summary>
    public class IngredientConfig
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#FFFFFF";
        public Vector2 Position { get; set; } = new();
        
        public GameColorType Color => ParseHex(ColorHex);

        private static GameColorType ParseHex(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex) || !hex.StartsWith("#"))
                return new GameColorType(255, 255, 255);
            try
            {
                var r = System.Convert.ToByte(hex.Substring(1, 2), 16);
                var g = System.Convert.ToByte(hex.Substring(3, 2), 16);
                var b = System.Convert.ToByte(hex.Substring(5, 2), 16);
                return new GameColorType(r, g, b);
            }
            catch { return new GameColorType(255, 255, 255); }
        }
    }

    /// <summary>手法配置</summary>
    public class TechniqueConfig
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public Vector2 Position { get; set; } = new();
        public bool CanSelectMultiple { get; set; } = false;
    }

    /// <summary>饮品配方</summary>
    public class DrinkRecipe
    {
        public Dictionary<string, int> Ingredients { get; set; } = new();
        public List<string> Techniques { get; set; } = new();
    }

    /// <summary>饮品配置</summary>
    public class DrinkConfig
    {
        public string Id { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DrinkRecipe Recipe { get; set; } = new();
        public bool IsDefault { get; set; } = false;
        public string ImageUrl { get; set; } = string.Empty;
    }

    /// <summary>调酒壶配置</summary>
    public class ShakerConfig
    {
        public string Id { get; set; } = "shaker_main";
        public Vector2 Position { get; set; } = new(400, 300);
        public int Width { get; set; } = 80;
        public int Height { get; set; } = 120;
    }
}
