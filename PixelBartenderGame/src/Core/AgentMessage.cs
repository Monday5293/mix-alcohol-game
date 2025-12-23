using System;
using System.Collections.Generic;

namespace PixelBartenderGame.Core
{
    /// <summary>
    /// 游戏智能体间通信的消息对象
    /// </summary>
    public class AgentMessage
    {
        /// <summary>消息类型枚举</summary>
        public enum MessageType
        {
            AddIngredient,
            AddTechnique,
            StartShaking,
            ShakeComplete,
            ShowDrinkResult,
            UpdateUI,
            ResetGame
        }

        public MessageType Type { get; set; }
        public object? Data { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
