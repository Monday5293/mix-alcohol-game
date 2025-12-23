using System.Collections.Generic;
using System.Linq;
using PixelBartenderGame.Agents;
using PixelBartenderGame.Config;

namespace PixelBartenderGame.Core
{
    /// <summary>饮品注册表和配方匹配</summary>
    public static class DrinkRegistry
    {
        private static Dictionary<string, DrinkConfig> _recipes = new();
        private static DrinkConfig? _defaultDrink;

        public static void Initialize(List<DrinkConfig> drinks)
        {
            foreach (var drink in drinks)
            {
                if (drink.IsDefault)
                    _defaultDrink = drink;
                else
                    _recipes[drink.Id] = drink;
            }

            if (_defaultDrink == null && drinks.Count > 0)
                _defaultDrink = drinks.LastOrDefault() ?? new DrinkConfig 
                { 
                    Id = "unknown", 
                    DisplayName = "未知混合物",
                    Description = "这杯饮品的效果未知...小心为上",
                    IsDefault = true
                };
        }

        public static DrinkConfig MatchRecipe(
            Dictionary<IngredientType, int> ingredients,
            List<TechniqueType> techniques)
        {
            foreach (var drink in _recipes.Values)
            {
                if (IsRecipeMatch(drink, ingredients, techniques))
                    return drink;
            }

            return _defaultDrink ?? new DrinkConfig 
            { 
                Id = "unknown", 
                DisplayName = "未知混合物",
                Description = "这杯饮品的效果未知...小心为上"
            };
        }

        private static bool IsRecipeMatch(
            DrinkConfig drink,
            Dictionary<IngredientType, int> ingredients,
            List<TechniqueType> techniques)
        {
            // 检查原料
            foreach (var req in drink.Recipe.Ingredients)
            {
                if (!int.TryParse(req.Value.ToString(), out var reqAmount))
                    return false;

                bool found = false;
                foreach (var ing in ingredients)
                {
                    if (ing.Key.ToString() == req.Key && ing.Value == reqAmount)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found) return false;
            }

            // 检查手法
            foreach (var tech in drink.Recipe.Techniques)
            {
                if (!System.Enum.TryParse<TechniqueType>(tech, out var techType))
                    return false;
                if (!techniques.Contains(techType))
                    return false;
            }

            return true;
        }
    }
}
