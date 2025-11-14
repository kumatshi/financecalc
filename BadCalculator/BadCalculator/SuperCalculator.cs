using System;
using System.Collections.Generic;
using System.Linq;

namespace BadCalculator
{
    public class SuperCalculator
    {
        private static Dictionary<int, string> ops = new Dictionary<int, string>();
        private static List<string> logList = new List<string>();

        static SuperCalculator()
        {
            ops.Add(1, "add");
            ops.Add(2, "sub");
            ops.Add(3, "mul");
            ops.Add(4, "div");
            ops.Add(5, "pow");
            ops.Add(6, "fact");
            ops.Add(7, "prime");
            ops.Add(8, "quad");
            ops.Add(9, "matrix");
            ops.Add(10, "stat");
            ops.Add(11, "trig");
            ops.Add(12, "combinatorics");
        }

        public object DoEverything(int cmd, params object[] parameters)
        {
            var startTime = DateTime.Now;
            object result = null;
            var operation = ops.ContainsKey(cmd) ? ops[cmd] : "unknown";

            try
            {
                switch (cmd)
                {
                    case 1:
                        if (parameters.Length >= 2 && parameters[0] is double && parameters[1] is double)
                        {
                            double a = (double)parameters[0];
                            double b = (double)parameters[1];
                            result = a + b;
                        }
                        break;
                    case 2:
                        if (parameters.Length >= 2 && parameters[0] is double && parameters[1] is double)
                        {
                            double a = (double)parameters[0];
                            double b = (double)parameters[1];
                            result = a - b;
                        }
                        break;
                    case 3:
                        if (parameters.Length >= 2 && parameters[0] is double && parameters[1] is double)
                        {
                            double a = (double)parameters[0];
                            double b = (double)parameters[1];
                            result = a * b;
                        }
                        break;
                    case 4:
                        if (parameters.Length >= 2 && parameters[0] is double && parameters[1] is double)
                        {
                            double a = (double)parameters[0];
                            double b = (double)parameters[1];
                            if (b != 0)
                            {
                                result = a / b;
                            }
                            else
                            {
                                result = "ERROR_DIV_ZERO";
                            }
                        }
                        break;
                    case 5:
                        if (parameters.Length >= 2 && parameters[0] is double && parameters[1] is double)
                        {
                            double a = (double)parameters[0];
                            double b = (double)parameters[1];
                            result = Math.Pow(a, b);
                        }
                        break;
                    case 6:
                        if (parameters.Length >= 1 && parameters[0] is double)
                        {
                            double a = (double)parameters[0];
                            if (a >= 0 && a == Math.Floor(a))
                            {
                                long fact = 1;
                                for (int i = 1; i <= (int)a; i++)
                                {
                                    fact *= i;
                                }
                                result = (double)fact;
                            }
                            else
                            {
                                result = "ERROR_INVALID_INPUT";
                            }
                        }
                        break;
                    case 7:
                        if (parameters.Length >= 1 && parameters[0] is double)
                        {
                            double a = (double)parameters[0];
                            if (a >= 2 && a == Math.Floor(a))
                            {
                                bool isPrime = true;
                                for (int i = 2; i <= Math.Sqrt(a); i++)
                                {
                                    if ((int)a % i == 0)
                                    {
                                        isPrime = false;
                                        break;
                                    }
                                }
                                result = isPrime ? "PRIME" : "NOT_PRIME";
                            }
                            else
                            {
                                result = "ERROR_INVALID_INPUT";
                            }
                        }
                        break;
                    case 8:
                        if (parameters.Length >= 3 && parameters[0] is double &&
                            parameters[1] is double && parameters[2] is double)
                        {
                            double a = (double)parameters[0];
                            double b = (double)parameters[1];
                            double c = (double)parameters[2];
                            double discriminant = b * b - 4 * a * c;
                            if (discriminant >= 0)
                            {
                                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                                result = new double[] { x1, x2 };
                            }
                            else
                            {
                                result = "ERROR_NO_REAL_ROOTS";
                            }
                        }
                        break;
                    case 9:
                        if (parameters.Length >= 1 && parameters[0] is double[,])
                        {
                            double[,] matrix = (double[,])parameters[0];
                            if (matrix.GetLength(0) > 0 && matrix.GetLength(1) > 0)
                            {
                                if (matrix.GetLength(0) == 2 && matrix.GetLength(1) == 2)
                                {
                                    result = matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
                                }
                                else
                                {
                                    result = "ERROR_UNSUPPORTED_MATRIX";
                                }
                            }
                        }
                        break;
                    case 10:
                        if (parameters.Length >= 1 && parameters[0] is double[])
                        {
                            double[] data = (double[])parameters[0];
                            if (data.Length > 0)
                            {
                                double sum = 0;
                                foreach (double num in data)
                                {
                                    sum += num;
                                }
                                double mean = sum / data.Length;

                                double variance = 0;
                                foreach (double num in data)
                                {
                                    variance += Math.Pow(num - mean, 2);
                                }
                                variance /= data.Length;

                                Dictionary<string, double> stats = new Dictionary<string, double>();
                                stats.Add("mean", mean);
                                stats.Add("variance", variance);
                                stats.Add("stddev", Math.Sqrt(variance));
                                result = stats;
                            }
                        }
                        break;
                    case 11:
                        if (parameters.Length >= 2 && parameters[0] is string && parameters[1] is double)
                        {
                            string trigFunc = (string)parameters[0];
                            double angle = (double)parameters[1];
                            switch (trigFunc)
                            {
                                case "sin":
                                    result = Math.Sin(angle);
                                    break;
                                case "cos":
                                    result = Math.Cos(angle);
                                    break;
                                case "tan":
                                    result = Math.Tan(angle);
                                    break;
                                default:
                                    result = "ERROR_UNKNOWN_TRIG_FUNCTION";
                                    break;
                            }
                        }
                        break;
                    case 12:
                        if (parameters.Length >= 2 && parameters[0] is double && parameters[1] is double)
                        {
                            double n = (double)parameters[0];
                            double k = (double)parameters[1];
                            if (n >= k && n == Math.Floor(n) && k == Math.Floor(k) && n >= 0 && k >= 0)
                            {
                                long comb = 1;
                                for (int i = 1; i <= k; i++)
                                {
                                    comb = comb * ((int)n - i + 1) / i;
                                }
                                result = (double)comb;
                            }
                            else
                            {
                                result = "ERROR_INVALID_INPUT";
                            }
                        }
                        break;
                    default:
                        result = "ERROR_UNKNOWN_OPERATION";
                        break;
                }
            }
            catch (Exception e)
            {
                result = "ERROR_EXCEPTION: " + e.Message;
            }

            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] CMD: {cmd}, PARAMS: {string.Join(", ", parameters)}, RESULT: {result}, TIME: {(DateTime.Now - startTime).TotalMilliseconds}ms";
            logList.Add(logEntry);
            Console.WriteLine(logEntry);

            return result;
        }

        public void PrintAllLogs()
        {
            foreach (string log in logList)
            {
                Console.WriteLine(log);
            }
        }

        public double AdvancedCalculation(string expression, Dictionary<string, double> variables)
        {
            if (expression.Contains("+"))
            {
                string[] parts = expression.Split('+');
                double sum = 0;
                foreach (string part in parts)
                {
                    sum += EvaluateExpression(part.Trim(), variables);
                }
                return sum;
            }
            else if (expression.Contains("*"))
            {
                string[] parts = expression.Split('*');
                double product = 1;
                foreach (string part in parts)
                {
                    product *= EvaluateExpression(part.Trim(), variables);
                }
                return product;
            }
            else
            {
                return EvaluateExpression(expression, variables);
            }
        }

        private double EvaluateExpression(string expr, Dictionary<string, double> vars)
        {
            if (vars.ContainsKey(expr))
            {
                return vars[expr];
            }
            try
            {
                return double.Parse(expr);
            }
            catch (FormatException)
            {
                return 0;
            }
        }
    }
}