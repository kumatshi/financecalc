using System;

class NumericalIntegration
{
    static void Main()
    {
        double a = 4.0;
        double b = 7.0;
        double h = 0.25;
        int n = (int)((b - a) / h) + 1;

        double[] x = new double[n];
        for (int i = 0; i < n; i++)
        {
            x[i] = a + i * h;
        }

        // Метод прямоугольников
        double rectIntegral = 0.0;
        for (int i = 0; i < n - 1; i++)
        {
            rectIntegral += Function(x[i]);
        }
        rectIntegral *= h;

        // Метод трапеций
        double trapIntegral = 0.5 * (Function(x[0]) + Function(x[n - 1]));
        for (int i = 1; i < n - 1; i++)
        {
            trapIntegral += Function(x[i]);
        }
        trapIntegral *= h;

        // Метод Симпсона
        double simpsonIntegral = Function(x[0]) + Function(x[n - 1]);
        for (int i = 1; i < n - 1; i += 2)
        {
            simpsonIntegral += 4 * Function(x[i]);
        }
        for (int i = 2; i < n - 2; i += 2)
        {
            simpsonIntegral += 2 * Function(x[i]);
        }
        simpsonIntegral *= h / 3;

        // Вывод результатов
        Console.WriteLine("Метод прямоугольников: " + rectIntegral);
        Console.WriteLine("Метод трапеций: " + trapIntegral);
        Console.WriteLine("Метод Симпсона: " + simpsonIntegral);
    }

    static double Function(double x)
    {
        return 1 / Math.Sqrt(x - 1);
    }
}
