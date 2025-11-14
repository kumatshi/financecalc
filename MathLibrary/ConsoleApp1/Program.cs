using MathLibrary.Refactored;

Console.WriteLine("== Демонстрация работы рефакторизованной MathLibrary ==\n");

var calculator = new MathCalculator();

// Демонстрация доступных операций
Console.WriteLine("Доступные операции: " + string.Join(", ", calculator.GetAvailableOperations()));

Console.WriteLine("\n--- Базовые арифметические операции ---");

double firstOperand = 10, secondOperand = 4;

Console.WriteLine($"Сложение: {firstOperand} + {secondOperand} = {calculator.ExecuteOperation("add", firstOperand, secondOperand)}");
Console.WriteLine($"Вычитание: {firstOperand} - {secondOperand} = {calculator.ExecuteOperation("subtract", firstOperand, secondOperand)}");
Console.WriteLine($"Умножение: {firstOperand} * {secondOperand} = {calculator.ExecuteOperation("multiply", firstOperand, secondOperand)}");
Console.WriteLine($"Деление: {firstOperand} / {secondOperand} = {calculator.ExecuteOperation("divide", firstOperand, secondOperand)}");

// Обработка ошибки деления на ноль
try
{
    Console.WriteLine($"Попытка деления на ноль: {firstOperand} / 0 = ?");
    calculator.ExecuteOperation("divide", firstOperand, 0);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

Console.WriteLine("\n--- Проверка чисел на простоту ---");

int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97 };

foreach (int number in numbersToCheck)
{
    double result = calculator.ExecuteOperation("isprime", number);
    bool isPrime = result > 0.5;
    Console.WriteLine($"Число {number} является простым? -> {isPrime}");
}

Console.WriteLine("\n--- Дополнительные математические операции ---");

// Возведение в степень
Console.WriteLine($"Возведение в степень: {2} ^ {8} = {calculator.ExecuteOperation("power", 2, 8)}");

// Факториал
try
{
    Console.WriteLine($"Факториал числа {5} = {calculator.ExecuteOperation("factorial", 5)}");
    Console.WriteLine($"Факториал числа {0} = {calculator.ExecuteOperation("factorial", 0)}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при вычислении факториала: {ex.Message}");
}

Console.WriteLine("\n--- Решение квадратных уравнений ---");

// Используем специализированный метод для получения двух корней
var quadraticSolver = new EquationSolver.QuadraticEquationSolver();

// Уравнение: x² - 5x + 6 = 0 (корни: 2 и 3)
if (quadraticSolver.TrySolveQuadratic(1, -5, 6, out double? root1, out double? root2))
{
    Console.WriteLine($"Уравнение x² - 5x + 6 = 0 имеет корни: x1 = {root1}, x2 = {root2}");
}

// Уравнение: x² + 1 = 0 (нет действительных корней)
if (!quadraticSolver.TrySolveQuadratic(1, 0, 1, out root1, out root2))
{
    Console.WriteLine("Уравнение x² + 1 = 0 не имеет действительных корней");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();