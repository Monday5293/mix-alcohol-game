using System;
using PixelBartenderGame.Core;
using PixelBartenderGame.Agents;
using PixelBartenderGame.Config;

namespace PixelBartenderGame.Tests
{
    class TestRunner
    {
        public static void RunAllTests()
        {
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("           运行单元测试");
            Console.WriteLine("════════════════════════════════════════\n");

            int passed = 0, failed = 0;

            // 测试1: 配置管理器加载
            try
            {
                Console.Write("✓ 测试1: 配置管理器单例... ");
                var mgr1 = ConfigurationManager.Instance;
                var mgr2 = ConfigurationManager.Instance;
                if (ReferenceEquals(mgr1, mgr2))
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试2: 智能体管理器
            try
            {
                Console.Write("✓ 测试2: 智能体管理器单例... ");
                var mgr1 = AgentManager.Instance;
                var mgr2 = AgentManager.Instance;
                if (ReferenceEquals(mgr1, mgr2))
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试3: 原料智能体
            try
            {
                Console.Write("✓ 测试3: 原料智能体... ");
                var ingredient = new IngredientAgent("test_ing");
                ingredient.Initialize();
                ingredient.AddAmount();
                if (ingredient.CurrentAmount == 1)
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试4: 手法智能体
            try
            {
                Console.Write("✓ 测试4: 手法智能体... ");
                var technique = new TechniqueAgent("test_tech");
                technique.Initialize();
                technique.Select();
                if (technique.IsSelected)
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试5: 调酒壶智能体
            try
            {
                Console.Write("✓ 测试5: 调酒壶智能体... ");
                var shaker = new ShakerAgent();
                shaker.Initialize();
                if (!shaker.IsShaking && shaker.SelectedIngredients.Count == 4)
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试6: 消息系统
            try
            {
                Console.Write("✓ 测试6: 消息系统... ");
                var msg = new AgentMessage
                {
                    Type = AgentMessage.MessageType.AddIngredient,
                    SenderId = "test",
                    ReceiverId = "shaker"
                };
                if (msg.Type == AgentMessage.MessageType.AddIngredient)
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试7: 游戏管理器
            try
            {
                Console.Write("✓ 测试7: 游戏管理器... ");
                var gameManager = new GameManager();
                gameManager.Initialize();
                if (gameManager.ConfigManager.Ingredients.Count > 0)
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            // 测试8: 配置加载验证
            try
            {
                Console.Write("✓ 测试8: 配置加载完整性... ");
                var gameManager = new GameManager();
                gameManager.Initialize();
                if (gameManager.ConfigManager.Ingredients.Count == 5 &&
                    gameManager.ConfigManager.Techniques.Count == 3 &&
                    gameManager.ConfigManager.Drinks.Count >= 3)
                {
                    Console.WriteLine("通过");
                    passed++;
                }
                else
                {
                    Console.WriteLine("失败");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                failed++;
            }

            Console.WriteLine("\n════════════════════════════════════════");
            Console.WriteLine($"结果: {passed} 通过, {failed} 失败");
            Console.WriteLine($"总计: {passed + failed} 个测试");
            Console.WriteLine("════════════════════════════════════════");
        }
    }
}
