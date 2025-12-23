using System;

namespace PixelBartenderGame.Core
{
    /// <summary>
    /// 二维向量
    /// </summary>
    public struct Vector2
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Vector2(float x = 0, float y = 0)
        {
            X = x;
            Y = y;
        }

        public static Vector2 Zero => new(0, 0);
    }

    /// <summary>
    /// 颜色结构体（游戏自定义）
    /// </summary>
    public struct GameColor
    {
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }

        public GameColor(byte r = 255, byte g = 255, byte b = 255)
        {
            R = r;
            G = g;
            B = b;
        }

        public static GameColor White => new(255, 255, 255);
        public static GameColor Black => new(0, 0, 0);
        public static GameColor Red => new(255, 0, 0);
        public static GameColor Green => new(0, 255, 0);
        public static GameColor Blue => new(0, 0, 255);
    }

    /// <summary>
    /// 矩形结构体（游戏自定义）
    /// </summary>
    public struct GameRectangle
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public GameRectangle(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public bool Contains(Vector2 point)
        {
            return point.X >= X && point.X <= X + Width &&
                   point.Y >= Y && point.Y <= Y + Height;
        }
    }

    /// <summary>
    /// 纹理占位符
    /// </summary>
    public class Texture2D
    {
        public string Id { get; set; } = string.Empty;
    }
}
