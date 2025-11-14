using System;

class pz_7
{
    static void Main()
    {
        // Начальные приближения для x1, x2, x3, x4
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0;
        double tolerance = 1e-6;
        int maxIterations = 1000;
        int iterations = 0;

        while (iterations < maxIterations)
        {
            double x1_new = (232 + 6 * x2 + 5 * x3 - 9 * x4) / 23;
            double x2_new = (-82 - 8 * x1_new + 2 * x3 - 5 * x4) / 22;
            double x3_new = (202 - 7 * x1_new + 6 * x2_new + x4) / 18;
            double x4_new = (-57 - 3 * x1_new - 5 * x2_new - 5 * x3_new) / -19;

            // Проверка на сходимость
            if (Math.Abs(x1 - x1_new) < tolerance &&
                Math.Abs(x2 - x2_new) < tolerance &&
                Math.Abs(x3 - x3_new) < tolerance &&
                Math.Abs(x4 - x4_new) < tolerance)
                break;

            x1 = x1_new;
            x2 = x2_new;
            x3 = x3_new;
            x4 = x4_new;
            iterations++;
        }

        // Вывод решения
        Console.WriteLine("Решение:");
        Console.WriteLine($"x1 = {x1}");
        Console.WriteLine($"x2 = {x2}");
        Console.WriteLine($"x3 = {x3}");
        Console.WriteLine($"x4 = {x4}");
        Console.WriteLine($"Количество итераций: {iterations}");
    }
}