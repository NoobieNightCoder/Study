using System;
using System.Collections.Generic;
using LinearAlgebra;

namespace Program
{
    public class ProgramRunner
    {
        private readonly ConsolePrinter printer;

        public ProgramRunner(ConsolePrinter newPrinter)
        {
            printer = newPrinter;
        }

        public void Run()
        {
            ShowMethods();
            ShowOperators();
            ShowConstructors();
            ShowErrors();
        }

        private void ShowMethods()
        {
            printer.PrintHeader("Методы интерфейса IMathVector");

            IMathVector a = new MathVector(new double[] { 1, 2, 3 });
            IMathVector b = new MathVector(new double[] { 4, 5, 6 });

            printer.PrintResult("a", a);
            printer.PrintResult("b", b);
            printer.PrintResult("a.Dimensions", a.Dimensions);
            printer.PrintResult("a[1]", a[1]);
            printer.PrintResult("a.Length", a.Length);
            printer.PrintResult("a.SumNumber(10)", a.SumNumber(10));
            printer.PrintResult("a.MultiplyNumber(2)", a.MultiplyNumber(2));
            printer.PrintResult("a.DivideNumber(2)", a.DivideNumber(2));
            printer.PrintResult("a.Sum(b)", a.Sum(b));
            printer.PrintResult("a.Multiply(b)", a.Multiply(b));
            printer.PrintResult("a.Divide(b)", a.Divide(b));
            printer.PrintResult("a.ScalarMultiply(b)", a.ScalarMultiply(b));
            printer.PrintResult("a.CalcDistance(b)", a.CalcDistance(b));

            a[0] = 100;
            printer.PrintResult("a после a[0] = 100", a);

            printer.PrintResult("Перебор a через foreach", string.Join(", ", ToList(a)));
        }

        private void ShowOperators()
        {
            printer.PrintHeader("Перегруженные операторы");

            var a = new MathVector(new double[] { 1, 2, 3 });
            var b = new MathVector(new double[] { 4, 5, 6 });

            printer.PrintResult("a + 1", a + 1);
            printer.PrintResult("a + b", a + b);
            printer.PrintResult("a - 1", a - 1);
            printer.PrintResult("a - b", a - b);
            printer.PrintResult("a * 2", a * 2);
            printer.PrintResult("a * b", a * b);
            printer.PrintResult("a / 2", a / 2);
            printer.PrintResult("a / b", a / b);
            printer.PrintResult("a % b", a % b);
        }

        private void ShowConstructors()
        {
            printer.PrintHeader("Единый конструктор");

            IMathVector fromArray = new MathVector(new double[] { 1, 2 });
            IMathVector fromList = new MathVector(new List<double> { 3, 4 });
            IMathVector fromVector = new MathVector((MathVector)fromArray);

            printer.PrintResult("Из массива", fromArray);
            printer.PrintResult("Из списка", fromList);
            printer.PrintResult("Из другого вектора", fromVector);
        }

        private void ShowErrors()
        {
            printer.PrintHeader("Обработка некорректных операций");

            IMathVector a = new MathVector(new double[] { 1, 2, 3 });
            IMathVector shortVector = new MathVector(new double[] { 1, 2 });
            IMathVector withZero = new MathVector(new double[] { 1, 0, 1 });

            TryExecute("Сложение векторов разной размерности", () => a.Sum(shortVector));
            TryExecute("Деление на число 0", () => a.DivideNumber(0));
            TryExecute("Деление на вектор с нулём", () => a.Divide(withZero));
            TryExecute("Обращение по индексу 5", () => a[5]);
            TryExecute("Создание пустого вектора", () => new MathVector(new double[0]));
        }

        private void TryExecute(string description, Func<object> action)
        {
            try
            {
                action();
                printer.PrintResult(description, "выполнено без ошибок");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is DivideByZeroException)
            {
                printer.PrintError($"{description}: {ex.Message}");
            }
        }

        private static List<double> ToList(IMathVector vector)
        {
            var result = new List<double>();
            foreach (double coordinate in vector)
            {
                result.Add(coordinate);
            }

            return result;
        }
    }
}