using System;
using System.Collections.Generic;
using PixelBartenderGame.Core;

namespace PixelBartenderGame.Agents
{
    /// <summary>
    /// 管理所有智能体的生命周期和消息路由
    /// </summary>
    public sealed class AgentManager
    {
        private static AgentManager? _instance;
        private readonly Dictionary<string, IGameAgent> _agents = new();
        private readonly Queue<AgentMessage> _messageQueue = new();

        public static AgentManager Instance
        {
            get { return _instance ??= new AgentManager(); }
        }

        /// <summary>注册智能体</summary>
        public void RegisterAgent(IGameAgent agent)
        {
            _agents[agent.Id] = agent;
            agent.Initialize();
        }

        /// <summary>发送消息</summary>
        public void SendMessage(AgentMessage message)
        {
            _messageQueue.Enqueue(message);
        }

        /// <summary>处理所有待处理消息</summary>
        public void ProcessMessages()
        {
            while (_messageQueue.Count > 0)
            {
                var message = _messageQueue.Dequeue();
                if (_agents.TryGetValue(message.ReceiverId, out var receiver))
                {
                    receiver.HandleMessage(message);
                }
            }
        }

        /// <summary>更新所有智能体</summary>
        public void UpdateAll(float deltaTime)
        {
            foreach (var agent in _agents.Values)
            {
                agent.Update(deltaTime);
            }
            ProcessMessages();
        }

        /// <summary>处理点击事件</summary>
        public void HandleClick(Vector2 clickPosition)
        {
            foreach (var agent in _agents.Values)
            {
                if (agent.CheckClick(clickPosition))
                {
                    break;
                }
            }
        }

        /// <summary>获取所有智能体</summary>
        public IEnumerable<IGameAgent> GetAll() => _agents.Values;

        /// <summary>获取特定智能体</summary>
        public T? GetAgent<T>(string id) where T : class, IGameAgent
        {
            return _agents.TryGetValue(id, out var agent) ? agent as T : null;
        }

        /// <summary>清空所有智能体</summary>
        public void Clear()
        {
            _agents.Clear();
            _messageQueue.Clear();
        }
    }
}
