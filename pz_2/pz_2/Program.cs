using System;

class GaussMethod
{
    static void Main()
    {
        const int n = 3; // Порядок системы
        double[,] a = new double[n, n + 1]; // Расширенная матрица
        double[] x = new double[n]; // Решения системы

        // Ввод элементов расширенной матрицы
        Console.WriteLine("Введите элементы расширенной матрицы:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n + 1; j++)
            {
                Console.Write($"a[{i + 1},{j + 1}] = ");
                a[i, j] = Convert.ToDouble(Console.ReadLine());
            }
        }

        // Прямой ход метода Гаусса
        for (int k = 0; k < n; k++)
        {
            // Нормализация строки
            for (int j = k + 1; j < n + 1; j++)
                a[k, j] /= a[k, k];
            a[k, k] = 1;

            // Обнуление элементов ниже главной диагонали
            for (int i = k + 1; i < n; i++)
            {
                double factor = a[i, k];
                for (int j = k; j < n + 1; j++)
                    a[i, j] -= factor * a[k, j];
            }
        }

        // Обратный ход метода Гаусса
        for (int i = n - 1; i >= 0; i--)
        {
            x[i] = a[i, n];
            for (int j = i + 1; j < n; j++)
                x[i] -= a[i, j] * x[j];
        }

        // Вывод решений
        Console.WriteLine("Решение системы:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"x[{i + 1}] = {x[i]:F4}");
        }

        // Проверка правильности решения
        Console.WriteLine("\nПроверка:");
        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
            {
                sum += a[i, j] * x[j];
            }
            Console.WriteLine($"Левая часть уравнения {i + 1}: {sum:F4}");
        }
    }
}
