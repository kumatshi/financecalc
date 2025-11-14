using System;
using System.Collections.Generic;

namespace BadCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ПЛОХОЙ КАЛЬКУЛЯТОР (ДО РЕФАКТОРИНГА) ===");
            SuperCalculator calc = new SuperCalculator();
            Console.WriteLine("\n1. Арифметические операции:");
            Console.WriteLine($"Сложение: {calc.DoEverything(1, 5.0, 3.0)}");
            Console.WriteLine($"Умножение: {calc.DoEverything(3, 4.0, 2.5)}");
            Console.WriteLine($"Деление на ноль: {calc.DoEverything(4, 5.0, 0.0)}");

            Console.WriteLine("\n2. Специальные операции:");
            Console.WriteLine($"Факториал 5: {calc.DoEverything(6, 5.0)}");
            Console.WriteLine($"Проверка простого числа 17: {calc.DoEverything(7, 17.0)}");
            Console.WriteLine($"Степень: {calc.DoEverything(5, 2.0, 3.0)}");

            Console.WriteLine("\n3. Квадратное уравнение:");
            Console.WriteLine($"Уравнение x²-5x+6=0: {ArrayToString(calc.DoEverything(8, 1.0, -5.0, 6.0) as double[])}");
            Console.WriteLine("\n4. Матричные операции:");
            double[,] matrix = { { 1, 2 }, { 3, 4 } };
            Console.WriteLine($"Детерминант матрицы: {calc.DoEverything(9, matrix)}");

            Console.WriteLine("\n5. Статистика:");
            double[] data = { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Статистика данных: {calc.DoEverything(10, data)}");

            Console.WriteLine("\n6. Тригонометрия:");
            Console.WriteLine($"Синус π/2: {calc.DoEverything(11, "sin", Math.PI / 2)}");

            Console.WriteLine("\n7. Комбинаторика:");
            Console.WriteLine($"C(5, 2): {calc.DoEverything(12, 5.0, 2.0)}");

            Console.WriteLine("\n8. Выражения:");
            Dictionary<string, double> vars = new Dictionary<string, double>
            {
                {"x", 5.0},
                {"y", 3.0}
            };
            Console.WriteLine($"Выражение x + y * 2: {calc.AdvancedCalculation("x + y * 2", vars)}");

            Console.WriteLine("\n9. Логи:");
            calc.PrintAllLogs();

            Console.WriteLine("\nНажмите любую клавишу для перехода к рефакторингу...");
            Console.ReadKey();
        }
        static string ArrayToString(double[] array)
        {
            return array != null ? $"[{string.Join(", ", array)}]" : "null";
        }
    }
}