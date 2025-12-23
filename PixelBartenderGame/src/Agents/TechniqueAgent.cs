using System.Collections.Generic;
using PixelBartenderGame.Core;
using PixelBartenderGame.Config;

namespace PixelBartenderGame.Agents
{
    public enum TechniqueType { Unknown, AddIce, Aging, Shake }

    public class TechniqueAgent : IGameAgent
    {
        public string Id { get; private set; }
        public TechniqueType Type { get; private set; }
        public string DisplayName { get; private set; }
        public Vector2 Position { get; private set; }
        public bool IsSelected { get; private set; }

        public TechniqueAgent(string id = "technique")
        {
            Id = id;
            Type = TechniqueType.Unknown;
            DisplayName = string.Empty;
            Position = new Vector2(0, 0);
            IsSelected = false;
        }

        public void Configure(TechniqueConfig config)
        {
            Position = config.Position;
            DisplayName = config.DisplayName;
            if (System.Enum.TryParse<TechniqueType>(config.Type, out var type))
                Type = type;
        }

        public void Initialize() { }

        public void Update(float deltaTime) { }

        public void HandleMessage(AgentMessage message)
        {
            if (message.Type == AgentMessage.MessageType.ResetGame)
                IsSelected = false;
        }

        public bool CheckClick(Vector2 clickPosition)
        {
            var techniqueBounds = new GameRectangle(
                (int)Position.X - 30, (int)Position.Y - 15, 60, 30
            );
            return techniqueBounds.Contains(clickPosition);
        }

        public void SendMessage(string receiverId, AgentMessage message)
        {
            message.SenderId = Id;
            message.ReceiverId = receiverId;
            AgentManager.Instance.SendMessage(message);
        }

        public void Select()
        {
            IsSelected = true;
        }

        public void Reset()
        {
            IsSelected = false;
        }
    }
}
