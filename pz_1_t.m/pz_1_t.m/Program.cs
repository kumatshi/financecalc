using System;

namespace pz_1_t.m
{
    class Program
    {
        static void Main(string[] args)
        {
            // Заданные значения и их погрешности
            double m = 1.6531;
            double dm = 0.0003;

            double n = 3.78;
            double dn = 0.002;

            double c = 0.158;
            double dc = 0.0005;

            // Вычисление Y
            double Y = (Math.Pow(m, 2) * n) / Math.Pow(c, 3);

            // Вычисление относительных погрешностей
            double delta_m = dm / m;
            double delta_n = dn / n;
            double delta_c = dc / c;

            // Вычисление относительной погрешности Y
            double delta_Y = 2 * delta_m + delta_n + 3 * delta_c;

            // Вычисление абсолютной погрешности Y
            double dY = Y * delta_Y;

            // Вывод результата
            Console.WriteLine($"Y = {Y:F2} ± {dY:F2}");
        }
    }
}
