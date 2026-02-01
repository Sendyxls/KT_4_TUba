using System;

namespace PrototypePattern
{

    public class Rectangle : IPrototype
    {
        public string Color { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public Point Position { get; set; }

        public Rectangle(string color, double width, double height, Point position)
        {
            Color = color;
            Width = width;
            Height = height;
            Position = position;
        }

        private Rectangle(Rectangle other)
        {
            Color = other.Color;
            Width = other.Width;
            Height = other.Height;
            Position = new Point(other.Position.X, other.Position.Y);
        }

        public IPrototype Clone()
        {
            return new Rectangle(this);
        }

        public override string ToString()
        {
            return $"Прямоугольник [Цвет: {Color}, Ширина: {Width}, Высота: {Height}, Позиция: ({Position.X}, {Position.Y})]";
        }
    }
}