using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PixelBartenderGame.Core;

namespace PixelBartenderGame.Config
{
    /// <summary>管理所有游戏配置的加载和访问</summary>
    public sealed class ConfigurationManager
    {
        private static ConfigurationManager? _instance;
        
        public List<IngredientConfig> Ingredients { get; private set; } = new();
        public List<TechniqueConfig> Techniques { get; private set; } = new();
        public List<DrinkConfig> Drinks { get; private set; } = new();

        public static ConfigurationManager Instance
        {
            get { return _instance ??= new ConfigurationManager(); }
        }

        /// <summary>加载所有配置</summary>
        public void LoadAllConfigurations()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configDir = Path.Combine(baseDir, "assets", "config");

            if (!Directory.Exists(configDir))
                Directory.CreateDirectory(configDir);

            Ingredients = LoadFromJson<List<IngredientConfig>>(
                Path.Combine(configDir, "ingredients.json")) ?? new();
            Techniques = LoadFromJson<List<TechniqueConfig>>(
                Path.Combine(configDir, "techniques.json")) ?? new();
            Drinks = LoadFromJson<List<DrinkConfig>>(
                Path.Combine(configDir, "drinks.json")) ?? new();
        }

        private static T? LoadFromJson<T>(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return default;

                var json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true,
                    WriteIndented = true
                };
                return JsonSerializer.Deserialize<T>(json, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"配置加载错误 {filePath}: {ex.Message}");
                return default;
            }
        }

        private static void SaveToJson<T>(string filePath, T data)
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"配置保存错误 {filePath}: {ex.Message}");
            }
        }
    }
}
