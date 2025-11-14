using System;

namespace practic_6_tm
{
    class Iterationsolver
    {
        static void Main()
        {
            // Начальные приближения (можно начать с 0)
            double x1 = 0, x2 = 0, x3 = 0, x4 = 0;

            // Число итераций и точность
            int maxIterations = 100;
            double tolerance = 1e-6;

            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                // Сохраняем старые значения для проверки точности
                double oldX1 = x1, oldX2 = x2, oldX3 = x3, oldX4 = x4;

                // Формулы для каждого x
                x1 = (232 + 6 * oldX2 + 5 * oldX3 - 9 * oldX4) / 23;
                x2 = (-82 - 8 * oldX1 + 2 * oldX3 - 5 * oldX4) / 22;
                x3 = (202 - 7 * oldX1 + 6 * oldX2 + oldX4) / 18;
                x4 = (-57 - 3 * oldX1 - 5 * oldX2 - 5 * oldX3) / -19;

                // Выводим текущие значения на каждой итерации
                Console.WriteLine($"Iteration {iteration + 1}: x1 = {x1:F6}, x2 = {x2:F6}, x3 = {x3:F6}, x4 = {x4:F6}");

                // Проверка на точность
                if (Math.Abs(x1 - oldX1) < tolerance && Math.Abs(x2 - oldX2) < tolerance &&
                    Math.Abs(x3 - oldX3) < tolerance && Math.Abs(x4 - oldX4) < tolerance)
                {
                    Console.WriteLine("Решение найдено!.");
                    break;
                }
            }
        }
    }
}