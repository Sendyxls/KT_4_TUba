using System;

namespace PrototypePattern
{

    public class Circle : IPrototype
    {
        public string Color { get; set; }
        public double Radius { get; set; }
        public Point Center { get; set; }

        public Circle(string color, double radius, Point center)
        {
            Color = color;
            Radius = radius;
            Center = center;
        }

        private Circle(Circle other)
        {
            Color = other.Color;
            Radius = other.Radius;
            Center = new Point(other.Center.X, other.Center.Y);
        }

        public IPrototype Clone()
        {
            return new Circle(this);
        }

        public Circle ShallowClone()
        {
            return (Circle)this.MemberwiseClone();
        }

        public override string ToString()
        {
            return $"Круг [Цвет: {Color}, Радиус: {Radius}, Центр: ({Center.X}, {Center.Y})]";
        }
    }
}