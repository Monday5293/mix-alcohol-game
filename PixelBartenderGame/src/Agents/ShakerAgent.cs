using System;
using System.Collections.Generic;
using System.Linq;
using PixelBartenderGame.Core;
using PixelBartenderGame.Config;

namespace PixelBartenderGame.Agents
{
    public class ShakerAgent : IGameAgent
    {
        public string Id => "shaker_main";
        public Dictionary<IngredientType, int> SelectedIngredients { get; private set; } = new();
        public List<TechniqueType> SelectedTechniques { get; private set; } = new();
        public bool IsShaking { get; private set; }
        public float ShakeProgress { get; private set; } = 0f;
        private float _shakeDuration = 0f;

        public void Initialize()
        {
            foreach (IngredientType type in Enum.GetValues(typeof(IngredientType)))
            {
                if (type != IngredientType.Unknown)
                    SelectedIngredients[type] = 0;
            }
        }

        public void Update(float deltaTime)
        {
            if (IsShaking && _shakeDuration > 0)
            {
                ShakeProgress += deltaTime / _shakeDuration;
                if (ShakeProgress >= 1f)
                {
                    IsShaking = false;
                    ShakeProgress = 1f;
                    CompleteShaking();
                }
            }
        }

        public void HandleMessage(AgentMessage message)
        {
            switch (message.Type)
            {
                case AgentMessage.MessageType.AddIngredient:
                    if (message.Data is IngredientType ingredientType)
                        AddIngredient(ingredientType);
                    break;

                case AgentMessage.MessageType.AddTechnique:
                    if (message.Data is TechniqueType techniqueType)
                        AddTechnique(techniqueType);
                    break;

                case AgentMessage.MessageType.StartShaking:
                    StartShaking();
                    break;

                case AgentMessage.MessageType.ResetGame:
                    Reset();
                    break;
            }
        }

        public bool CheckClick(Vector2 clickPosition)
        {
            var shakerBounds = new GameRectangle(400, 300, 80, 120);
            return shakerBounds.Contains(clickPosition) && !IsShaking;
        }

        public void SendMessage(string receiverId, AgentMessage message)
        {
            message.SenderId = Id;
            message.ReceiverId = receiverId;
            AgentManager.Instance.SendMessage(message);
        }

        private void AddIngredient(IngredientType type)
        {
            if (SelectedIngredients[type] < 10)
                SelectedIngredients[type]++;
        }

        private void AddTechnique(TechniqueType type)
        {
            if (!SelectedTechniques.Contains(type))
                SelectedTechniques.Add(type);
        }

        private void StartShaking()
        {
            IsShaking = true;
            _shakeDuration = 5f;
            ShakeProgress = 0f;
        }

        private void CompleteShaking()
        {
            // 停止摇晃
            IsShaking = false;
            
            // 匹配配方但不在这里重置
            // 让UI处理结果显示和重置
        }

        private void Reset()
        {
            foreach (var key in SelectedIngredients.Keys.ToList())
                SelectedIngredients[key] = 0;
            SelectedTechniques.Clear();
            IsShaking = false;
            ShakeProgress = 0f;
        }
    }
}
