using System;
using System.Collections.Generic;

namespace MathLibrary.Refactored
{
    public interface IMathOperation
    {
        string OperationName { get; }
        double Calculate(params double[] operands);
        bool ValidateOperands(params double[] operands);
    }

    public class BasicMathOperations
    {
        public class Addition : IMathOperation
        {
            public string OperationName => "Сложение";

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для сложения требуется 2 операнда");
                return operands[0] + operands[1];
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 2;
            }
        }

        public class Subtraction : IMathOperation
        {
            public string OperationName => "Вычитание";

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для вычитания требуется 2 операнда");
                return operands[0] - operands[1];
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 2;
            }
        }

        public class Multiplication : IMathOperation
        {
            public string OperationName => "Умножение";

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для умножения требуется 2 операнда");
                return operands[0] * operands[1];
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 2;
            }
        }

        public class Division : IMathOperation
        {
            public string OperationName => "Деление";
            private const double MIN_DIVISOR = 1e-10;

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для деления требуется 2 операнда");

                if (Math.Abs(operands[1]) < MIN_DIVISOR)
                    throw new DivideByZeroException("Делитель не может быть равен нулю.");

                return operands[0] / operands[1];
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 2;
            }
        }
    }

    public class AdvancedMathOperations
    {
        public class PowerOperation : IMathOperation
        {
            public string OperationName => "Возведение в степень";

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для возведения в степень требуется 2 операнда");
                return Math.Pow(operands[0], operands[1]);
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 2;
            }
        }

        public class FactorialOperation : IMathOperation
        {
            public string OperationName => "Факториал";
            private const int MAX_FACTORIAL = 20;

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для факториала требуется 1 операнд");

                int number = (int)operands[0];
                if (number < 0)
                    throw new ArgumentException("Факториал определен только для неотрицательных чисел.");
                if (number > MAX_FACTORIAL)
                    throw new ArgumentException($"Факториал вычисляется только для чисел до {MAX_FACTORIAL}");

                long result = 1;
                for (int i = 2; i <= number; i++)
                {
                    result *= i;
                }
                return result;
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 1 && operands[0] >= 0;
            }
        }
    }

    public class NumberAnalysis
    {
        public class PrimeCheckOperation : IMathOperation
        {
            public string OperationName => "Проверка на простое число";
            private const int FIRST_PRIME_NUMBER = 2;

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для проверки на простое число требуется 1 операнд");

                int number = (int)operands[0];
                return IsPrime(number) ? 1 : 0;
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 1;
            }

            private bool IsPrime(int number)
            {
                if (number < FIRST_PRIME_NUMBER) return false;
                if (number == FIRST_PRIME_NUMBER) return true;
                if (number % 2 == 0) return false;

                var boundary = (int)Math.Floor(Math.Sqrt(number));

                for (int i = 3; i <= boundary; i += 2)
                {
                    if (number % i == 0)
                        return false;
                }

                return true;
            }
        }
    }

    public class EquationSolver
    {
        public class QuadraticEquationSolver : IMathOperation
        {
            public string OperationName => "Решение квадратного уравнения";
            private const int DISCRIMINANT_COEFFICIENT = 4;

            public double Calculate(params double[] operands)
            {
                if (!ValidateOperands(operands))
                    throw new ArgumentException("Для решения квадратного уравнения требуется 3 коэффициента");

                double quadraticCoefficient = operands[0];
                double linearCoefficient = operands[1];
                double constantTerm = operands[2];

                if (Math.Abs(quadraticCoefficient) < 1e-10)
                    throw new ArgumentException("Коэффициент 'a' не может быть равен нулю.");

                double discriminant = linearCoefficient * linearCoefficient -
                                    DISCRIMINANT_COEFFICIENT * quadraticCoefficient * constantTerm;

                if (discriminant < 0)
                    throw new InvalidOperationException("Действительных корней нет");

                return (-linearCoefficient + Math.Sqrt(discriminant)) / (2 * quadraticCoefficient);
            }

            public bool ValidateOperands(params double[] operands)
            {
                return operands.Length == 3;
            }

            public bool TrySolveQuadratic(double quadraticCoefficient, double linearCoefficient,
                                        double constantTerm, out double? firstRoot, out double? secondRoot)
            {
                firstRoot = null;
                secondRoot = null;

                if (Math.Abs(quadraticCoefficient) < 1e-10)
                    return false;

                double discriminant = linearCoefficient * linearCoefficient -
                                    DISCRIMINANT_COEFFICIENT * quadraticCoefficient * constantTerm;

                if (discriminant < 0)
                    return false;
                else if (Math.Abs(discriminant) < 1e-10)
                {
                    firstRoot = -linearCoefficient / (2 * quadraticCoefficient);
                    secondRoot = firstRoot;
                    return true;
                }
                else
                {
                    firstRoot = (-linearCoefficient + Math.Sqrt(discriminant)) / (2 * quadraticCoefficient);
                    secondRoot = (-linearCoefficient - Math.Sqrt(discriminant)) / (2 * quadraticCoefficient);
                    return true;
                }
            }
        }
    }

    public class MathCalculator
    {
        private readonly Dictionary<string, IMathOperation> _operations;

        public MathCalculator()
        {
            _operations = new Dictionary<string, IMathOperation>(StringComparer.OrdinalIgnoreCase)
            {
                ["add"] = new BasicMathOperations.Addition(),
                ["subtract"] = new BasicMathOperations.Subtraction(),
                ["multiply"] = new BasicMathOperations.Multiplication(),
                ["divide"] = new BasicMathOperations.Division(),
                ["power"] = new AdvancedMathOperations.PowerOperation(),
                ["factorial"] = new AdvancedMathOperations.FactorialOperation(),
                ["isprime"] = new NumberAnalysis.PrimeCheckOperation(),
                ["quadratic"] = new EquationSolver.QuadraticEquationSolver()
            };
        }

        public double ExecuteOperation(string operationName, params double[] operands)
        {
            if (!_operations.ContainsKey(operationName))
                throw new ArgumentException($"Неизвестная операция: {operationName}");

            var operation = _operations[operationName];

            Console.WriteLine($"[LOG] Выполнение операции: {operation.OperationName}");
            Console.WriteLine($"[LOG] Операнды: {string.Join(", ", operands)}");

            try
            {
                var result = operation.Calculate(operands);
                Console.WriteLine($"[LOG] Результат: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка при выполнении {operation.OperationName}: {ex.Message}");
                throw;
            }
        }

        public void RegisterOperation(string name, IMathOperation operation)
        {
            _operations[name] = operation;
        }

        public IEnumerable<string> GetAvailableOperations()
        {
            return _operations.Keys;
        }
    }
}