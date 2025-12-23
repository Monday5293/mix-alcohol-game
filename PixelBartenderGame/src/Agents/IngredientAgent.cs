using System.Collections.Generic;
using PixelBartenderGame.Core;
using PixelBartenderGame.Config;
using GameColorType = PixelBartenderGame.Core.GameColor;

namespace PixelBartenderGame.Agents
{
    public enum IngredientType { Unknown, Adelhyde, BronsonExtract, PowderedDelta, Flanergide, Karmotrine }

    public class IngredientAgent : IGameAgent
    {
        public string Id { get; private set; }
        public IngredientType Type { get; private set; }
        public GameColorType DisplayColor { get; private set; }
        public Vector2 Position { get; private set; }
        public int CurrentAmount { get; private set; }

        public IngredientAgent(string id = "ingredient")
        {
            Id = id;
            Type = IngredientType.Unknown;
            DisplayColor = new GameColorType(255, 255, 255);
            Position = new Vector2(0, 0);
            CurrentAmount = 0;
        }

        public void Configure(IngredientConfig config)
        {
            Position = config.Position;
            DisplayColor = config.Color;
            if (System.Enum.TryParse<IngredientType>(config.Type, out var type))
                Type = type;
        }

        public void Initialize() { }

        public void Update(float deltaTime) { }

        public void HandleMessage(AgentMessage message)
        {
            if (message.Type == AgentMessage.MessageType.ResetGame)
                CurrentAmount = 0;
        }

        public bool CheckClick(Vector2 clickPosition)
        {
            var ingredientBounds = new GameRectangle(
                (int)Position.X - 20, (int)Position.Y - 20, 40, 40
            );
            return ingredientBounds.Contains(clickPosition);
        }

        public void SendMessage(string receiverId, AgentMessage message)
        {
            message.SenderId = Id;
            message.ReceiverId = receiverId;
            AgentManager.Instance.SendMessage(message);
        }

        public void AddAmount()
        {
            if (CurrentAmount < 10)
                CurrentAmount++;
        }

        public void Reset()
        {
            CurrentAmount = 0;
        }
    }
}
