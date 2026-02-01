using System;
using System.Collections.Generic;
using System.Linq;

namespace PrototypePattern
{

    public class Triangle : IPrototype
    {
        public string Color { get; set; }
        public List<Point> Vertices { get; set; }

        public Triangle(string color, List<Point> vertices)
        {
            Color = color;
            Vertices = new List<Point>();
            foreach (var vertex in vertices)
            {
                Vertices.Add(new Point(vertex.X, vertex.Y));
            }
        }

        private Triangle(Triangle other)
        {
            Color = other.Color;
            Vertices = new List<Point>();

            foreach (var vertex in other.Vertices)
            {
                Vertices.Add(new Point(vertex.X, vertex.Y));
            }
        }

        public IPrototype Clone()
        {
            return new Triangle(this);
        }

        public override string ToString()
        {
            var verticesStr = string.Join(", ", Vertices.Select(v => $"({v.X}, {v.Y})"));
            return $"Треугольник [Цвет: {Color}, Вершины: {verticesStr}]";
        }
    }
}