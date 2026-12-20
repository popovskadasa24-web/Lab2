using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ShapesOopApp
{
 
    public class InvalidDimensionException : Exception
    {
        public InvalidDimensionException() { }
        public InvalidDimensionException(string message) : base(message) { }
        public InvalidDimensionException(string message, Exception inner) : base(message, inner) { }
    }

    public abstract class Shape : IComparable<Shape>
    {
        private string _name = string.Empty;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назва фігури не може бути порожньою.");
                }
                _name = value.Trim();
            }
        }

        protected Shape(string name)
        {
            Name = name;
        }

        public abstract double GetArea();

        public virtual double GetPerimeter() => 0;

        public virtual string GetInfo() =>
            $"{Name} | Площа: {GetArea():F2} | Периметр: {GetPerimeter():F2}";

        // Природне сортування за зростанням площі
        public int CompareTo(Shape? other)
        {
            if (other is null) return 1;
            return GetArea().CompareTo(other.GetArea());
        }
    }

    public class Circle : Shape
    {
        private double _radius;

        public double Radius
        {
            get => _radius;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
                {
                    throw new InvalidDimensionException("Радіус кола має бути більшим за 0.");
                }
                _radius = value;
            }
        }

        public Circle(double radius) : base("Коло")
        {
            Radius = radius;
        }

        public override double GetArea() => Math.PI * Radius * Radius;

        public override double GetPerimeter() => 2 * Math.PI * Radius;

        public override string GetInfo() =>
            $"[Коло] Радіус: {Radius:F2} | Площа: {GetArea():F2} | Периметр: {GetPerimeter():F2}";
    }

    public class Rectangle : Shape
    {
        private double _width;
        private double _height;

        public double Width
        {
            get => _width;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
                {
                    throw new InvalidDimensionException("Ширина прямокутника має бути більшою за 0.");
                }
                _width = value;
            }
        }

        public double Height
        {
            get => _height;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
                {
                    throw new InvalidDimensionException("Висота прямокутника має бути більшою за 0.");
                }
                _height = value;
            }
        }

        public Rectangle(double width, double height) : base("Прямокутник")
        {
            Width = width;
            Height = height;
        }

        public override double GetArea() => Width * Height;

        public override double GetPerimeter() => 2 * (Width + Height);

        public override string GetInfo() =>
            $"[Прямокутник] {Width:F2} x {Height:F2} | Площа: {GetArea():F2} | Периметр: {GetPerimeter():F2}";
    }
 
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            List<Shape> shapes = new List<Shape>
            {
                new Circle(5),
                new Rectangle(4, 6)
            };

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n=== ГЕОМЕТРИЧНІ ФІГУРИ (ВАРІАНТ 1) ===");
                Console.WriteLine("1. Вихід");
                Console.WriteLine("2. Додати фігуру");
                Console.WriteLine("3. Показати всі фігури колекції");
                Console.WriteLine("4. Відсортувати фігури за площею та показати результат");
                Console.WriteLine("5. Показати сумарну площу та периметр колекції");

                int choice = ReadInt("Оберіть пункт (1–5): ", 1, 5);

                isRunning = choice switch
                {
                    1 => HandleExit(),
                    2 => HandleAddShape(shapes),
                    3 => HandleShowAll(shapes),
                    4 => HandleSortByArea(shapes),
                    5 => HandleShowTotals(shapes),
                    _ => true
                };
            }
        }

        static bool HandleExit()
        {
            Console.WriteLine("Роботу завершено.");
            return false;
        }

        static bool HandleAddShape(List<Shape> shapes)
        {
            Console.WriteLine("\nОберіть тип фігури: 1 — Коло, 2 — Прямокутник");
            int type = ReadInt("Тип (1 або 2): ", 1, 2);

            try
            {
                if (type == 1)
                {
                    double radius = ReadDouble("Введіть радіус кола: ");
                    shapes.Add(new Circle(radius));
                    Console.WriteLine("Коло успішно додано.");
                }
                else
                {
                    double width = ReadDouble("Введіть ширину прямокутника: ");
                    double height = ReadDouble("Введіть висоту прямокутника: ");
                    shapes.Add(new Rectangle(width, height));
                    Console.WriteLine("Прямокутник успішно додано.");
                }
            }
            catch (InvalidDimensionException ex)
            {
                Console.WriteLine($"[ПОМИЛКА РОЗМІРУ]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Непередбачена помилка: {ex.Message}");
            }

            return true;
        }

        static bool HandleShowAll(List<Shape> shapes)
        {
            Console.WriteLine("\n--- Усі фігури колекції ---");
            if (shapes.Count == 0)
            {
                Console.WriteLine("Колекція порожня.");
                return true;
            }

            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.GetInfo());
            }

            return true;
        }

        static bool HandleSortByArea(List<Shape> shapes)
        {
            if (shapes.Count == 0)
            {
                Console.WriteLine("Колекція порожня. Немає фігур для сортування.");
                return true;
            }

            shapes.Sort();
            Console.WriteLine("\n--- Фігури, відсортовані за площею (від найменшої до найбільшої) ---");
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.GetInfo());
            }

            return true;
        }

        static bool HandleShowTotals(List<Shape> shapes)
        {
            if (shapes.Count == 0)
            {
                Console.WriteLine("Колекція порожня.");
                return true;
            }

            double totalArea = 0;
            double totalPerimeter = 0;

            foreach (Shape shape in shapes)
            {
                totalArea += shape.GetArea();
                totalPerimeter += shape.GetPerimeter();
            }

            Console.WriteLine("\n--- Підсумкові показники колекції ---");
            Console.WriteLine($"Кількість фігур:   {shapes.Count}");
            Console.WriteLine($"Сумарна площа:     {totalArea:F2}");
            Console.WriteLine($"Сумарний периметр: {totalPerimeter:F2}");
            return true;
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim().Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    return value;
                }
                Console.WriteLine("Некоректне число. Спробуйте ще раз.");
            }
        }
    }
}