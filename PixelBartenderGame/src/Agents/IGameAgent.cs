namespace PixelBartenderGame.Agents
{
    /// <summary>
    /// 所有游戏智能体的基础接口
    /// </summary>
    public interface IGameAgent
    {
        /// <summary>唯一标识符</summary>
        string Id { get; }

        /// <summary>初始化智能体</summary>
        void Initialize();

        /// <summary>每帧更新</summary>
        void Update(float deltaTime);

        /// <summary>处理收到的消息</summary>
        void HandleMessage(Core.AgentMessage message);

        /// <summary>检查点击事件</summary>
        bool CheckClick(Core.Vector2 clickPosition);

        /// <summary>发送消息</summary>
        void SendMessage(string receiverId, Core.AgentMessage message);
    }
}
