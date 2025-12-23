using System;
using System.Collections.Generic;
using PixelBartenderGame.Agents;
using PixelBartenderGame.Config;
using PixelBartenderGame.Core;

namespace PixelBartenderGame.Core
{
    public class GameManager
    {
        public ConfigurationManager ConfigManager { get; private set; }
        public AgentManager AgentManager { get; private set; }
        public ShakerAgent ShakerAgent { get; private set; }

        public GameManager()
        {
            ConfigManager = ConfigurationManager.Instance;
            AgentManager = Agents.AgentManager.Instance;
            ShakerAgent = new ShakerAgent();
        }

        public void Initialize()
        {
            ConfigManager.LoadAllConfigurations();
            DrinkRegistry.Initialize(ConfigManager.Drinks);

            // 注册原料智能体
            foreach (var config in ConfigManager.Ingredients)
            {
                var agent = new IngredientAgent($"ingredient_{config.Id}");
                agent.Configure(config);
                AgentManager.RegisterAgent(agent);
            }

            // 注册手法智能体
            foreach (var config in ConfigManager.Techniques)
            {
                var agent = new TechniqueAgent($"technique_{config.Id}");
                agent.Configure(config);
                AgentManager.RegisterAgent(agent);
            }

            // 注册调酒壶
            ShakerAgent.Initialize();
            AgentManager.RegisterAgent(ShakerAgent);

            Console.WriteLine("✓ GameManager 已初始化");
            Console.WriteLine($"  - {ConfigManager.Ingredients.Count} 种原料");
            Console.WriteLine($"  - {ConfigManager.Techniques.Count} 种手法");
            Console.WriteLine($"  - {ConfigManager.Drinks.Count} 种饮品");
        }

        public void Update(float deltaTime)
        {
            AgentManager.UpdateAll(deltaTime);
        }

        public void HandleClick(Vector2 position)
        {
            AgentManager.HandleClick(position);
        }

        public void Reset()
        {
            var message = new AgentMessage
            {
                Type = AgentMessage.MessageType.ResetGame,
                ReceiverId = "all"
            };
            foreach (var agent in AgentManager.GetAll())
            {
                message.ReceiverId = agent.Id;
                AgentManager.SendMessage(message);
            }
            AgentManager.ProcessMessages();
        }
    }
}
