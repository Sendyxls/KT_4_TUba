using System;
using System.Collections.Generic;

namespace PrototypePattern
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========== ДЕМОНСТРАЦИЯ ПАТТЕРНА ПРОТОТИП ===========\n");

            Console.WriteLine("1. СОЗДАНИЕ ОРИГИНАЛЬНЫХ ОБЪЕКТОВ:");

            var originalCircle = new Circle("Красный", 10.5, new Point(0, 0));
            var originalRectangle = new Rectangle("Синий", 5, 10, new Point(1, 1));
            var originalTriangle = new Triangle("Зеленый",
                new List<Point> { new Point(0, 0), new Point(1, 0), new Point(0, 1) });

            Console.WriteLine($"Оригинальный круг: {originalCircle}");
            Console.WriteLine($"Оригинальный прямоугольник: {originalRectangle}");
            Console.WriteLine($"Оригинальный треугольник: {originalTriangle}\n");

            Console.WriteLine("2. КЛОНИРОВАНИЕ ОБЪЕКТОВ:");

            var clonedCircle = (Circle)originalCircle.Clone();
            var clonedRectangle = (Rectangle)originalRectangle.Clone();
            var clonedTriangle = (Triangle)originalTriangle.Clone();

            Console.WriteLine($"Клонированный круг: {clonedCircle}");
            Console.WriteLine($"Клонированный прямоугольник: {clonedRectangle}");
            Console.WriteLine($"Клонированный треугольник: {clonedTriangle}\n");
            Console.WriteLine("3. ПРОВЕРКА НЕЗАВИСИМОСТИ ОРИГИНАЛА И КОПИИ:");

            originalCircle.Color = "Желтый";
            originalCircle.Radius = 20.0;
            originalCircle.Center.X = 100;

            originalRectangle.Color = "Фиолетовый";
            originalRectangle.Width = 15;
            originalRectangle.Height = 20;
            originalRectangle.Position.X = 200;

            originalTriangle.Color = "Оранжевый";
            originalTriangle.Vertices[0].X = 300;

            Console.WriteLine("После изменений в оригиналах:");
            Console.WriteLine($"Оригинальный круг: {originalCircle}");
            Console.WriteLine($"Клонированный круг: {clonedCircle}");
            Console.WriteLine();
            Console.WriteLine($"Оригинальный прямоугольник: {originalRectangle}");
            Console.WriteLine($"Клонированный прямоугольник: {clonedRectangle}");
            Console.WriteLine();
            Console.WriteLine($"Оригинальный треугольник: {originalTriangle}");
            Console.WriteLine($"Клонированный треугольник: {clonedTriangle}\n");

            Console.WriteLine("4. ДЕМОНСТРАЦИЯ ГЛУБОКОГО КОПИРОВАНИЯ:");

            var circle1 = new Circle("Белый", 5.0, new Point(0, 0));
            var circle2 = (Circle)circle1.ShallowClone();
            var circle3 = (Circle)circle1.Clone();

            Console.WriteLine($"Исходный круг: Центр({circle1.Center.X}, {circle1.Center.Y})");
            Console.WriteLine($"Поверхностная копия: Центр({circle2.Center.X}, {circle2.Center.Y})");
            Console.WriteLine($"Глубокая копия: Центр({circle3.Center.X}, {circle3.Center.Y})");

            circle1.Center.X = 999;

            Console.WriteLine("\nПосле изменения центра в исходном объекте:");
            Console.WriteLine($"Исходный круг: Центр({circle1.Center.X}, {circle1.Center.Y})");
            Console.WriteLine($"Поверхностная копия (изменилась!): Центр({circle2.Center.X}, {circle2.Center.Y})");
            Console.WriteLine($"Глубокая копия (не изменилась): Центр({circle3.Center.X}, {circle3.Center.Y})");

            Console.WriteLine("\n5. ИСПОЛЬЗОВАНИЕ МЕНЕДЖЕРА ПРОТОТИПОВ:");

            var prototypeManager = new PrototypeManager();

            var redCircle = new Circle("Красный", 10, new Point(0, 0));
            var blueRectangle = new Rectangle("Синий", 20, 30, new Point(0, 0));

            prototypeManager.AddPrototype("Маленький красный круг", redCircle);
            prototypeManager.AddPrototype("Большой синий прямоугольник", blueRectangle);

            var newCircle = (Circle)prototypeManager.GetPrototype("Маленький красный круг");
            var newRectangle = (Rectangle)prototypeManager.GetPrototype("Большой синий прямоугольник");

            Console.WriteLine($"Создан из прототипа: {newCircle}");
            Console.WriteLine($"Создан из прототипа: {newRectangle}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}