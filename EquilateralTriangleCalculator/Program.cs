using System;

namespace EquilateralTriangleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Калькулятор параметров равностороннего треугольника ===");

            double side;
            while (true)
            {
                Console.Write("Введите длину стороны треугольника: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out side) && side > 0)
                {
                    break;
                }
                Console.WriteLine("Ошибка: введите положительное число.");
            }

            double area = (Math.Pow(side, 2) * Math.Sqrt(3)) / 4;

            double height = (side * Math.Sqrt(3)) / 2;

            double inscribedRadius = (side * Math.Sqrt(3)) / 6;

            double circumscribedRadius = (side * Math.Sqrt(3)) / 3;

            Console.WriteLine("\n--- Результаты вычислений ---");
            Console.WriteLine($"Сторона треугольника:          {side:F2}");
            Console.WriteLine($"Площадь:                       {area:F2}");
            Console.WriteLine($"Высота:                        {height:F2}");
            Console.WriteLine($"Радиус вписанной окружности:   {inscribedRadius:F2}");
            Console.WriteLine($"Радиус описанной окружности:   {circumscribedRadius:F2}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}