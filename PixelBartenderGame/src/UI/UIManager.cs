using System;
using System.Collections.Generic;
using System.Linq;
using PixelBartenderGame.Agents;
using PixelBartenderGame.Config;

namespace PixelBartenderGame.Core
{
    public class UIManager
    {
        public GameManager GameManager { get; private set; }
        public DrinkConfig? CurrentResult { get; private set; }
        public bool IsShowingResult { get; private set; }

        public UIManager(GameManager gameManager)
        {
            GameManager = gameManager;
        }

        public void HandleMessage(AgentMessage message)
        {
            switch (message.Type)
            {
                case AgentMessage.MessageType.ShowDrinkResult:
                    if (message.Data is DrinkConfig drink)
                    {
                        CurrentResult = drink;
                        IsShowingResult = true;
                    }
                    break;

                case AgentMessage.MessageType.ResetGame:
                    CurrentResult = null;
                    IsShowingResult = false;
                    break;
            }
        }

        public void Reset()
        {
            CurrentResult = null;
            IsShowingResult = false;
            GameManager.Reset();
        }

        public List<IngredientAgent> GetIngredientAgents()
        {
            return GameManager.AgentManager.GetAll()
                .OfType<IngredientAgent>()
                .ToList();
        }

        public List<TechniqueAgent> GetTechniqueAgents()
        {
            return GameManager.AgentManager.GetAll()
                .OfType<TechniqueAgent>()
                .ToList();
        }

        public ShakerAgent GetShakerAgent()
        {
            return GameManager.ShakerAgent;
        }
    }
}
