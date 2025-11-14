using System;

class GaussMethod
{
    static void Main()
    {
        const int n = 4; // Порядок системы
        double[,] a = {
            { 1, 2, -1, -7, -23 },
            { 8, 0, -9, -3, 39 },
            { 2, -3, 7, 1, -7 },
            { 1, -5, -6, 8, 30 }
        };

        double[] x = new double[n]; // Решения системы

        // Прямой ход
        for (int k = 0; k < n; k++)
        {
            for (int i = k + 1; i < n; i++)
            {
                double factor = a[i, k] / a[k, k];
                for (int j = k; j < n + 1; j++)
                {
                    a[i, j] -= factor * a[k, j];
                }
            }
        }

        // Обратный ход
        for (int i = n - 1; i >= 0; i--)
        {
            x[i] = a[i, n];
            for (int j = i + 1; j < n; j++)
            {
                x[i] -= a[i, j] * x[j];
            }
            x[i] /= a[i, i];
        }

        // Вывод решений
        Console.WriteLine("Решение системы:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"x[{i + 1}] = {x[i]:F4}");
        }
    }
}
