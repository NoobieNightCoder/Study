using System;
using System.Collections;
using System.Globalization;

namespace LinearAlgebra
{
    public class MathVector : IMathVector, IEnumerable<double>
    {
        private readonly double[] coordinates;

        public MathVector(IEnumerable<double> coords)
        {
            if (coords == null)
            {
                throw new ArgumentNullException(nameof(coords));
            }

            coordinates = coords.ToArray();

            if (coordinates.Length == 0)
            {
                throw new ArgumentException("Вектор должен содержать хотя бы одну координату.", nameof(coords));
            }
        }

        public int Dimensions => coordinates.Length;

        public double this[int i]
        {
            get
            {
                CheckIndex(i);
                return coordinates[i];
            }
            set
            {
                CheckIndex(i);
                coordinates[i] = value;
            }
        }

        public double Length => Math.Sqrt(ScalarMultiply(this));

        public IMathVector SumNumber(double number)
        {
            return Transform(x => x + number);
        }

        public IMathVector MultiplyNumber(double number)
        {
            return Transform(x => x * number);
        }

        public IMathVector DivideNumber(double number)
        {
            if (number == 0)
            {
                throw new DivideByZeroException("Деление вектора на ноль.");
            }

            return Transform(x => x / number);
        }

        public IMathVector Sum(IMathVector vector)
        {
            return Combine(vector, (a, b) => a + b);
        }

        public IMathVector Multiply(IMathVector vector)
        {
            return Combine(vector, (a, b) => a * b);
        }

        public IMathVector Divide(IMathVector vector)
        {
            CheckSameDimensions(vector);

            for (int i = 0; i < vector.Dimensions; i++)
            {
                if (vector[i] == 0)
                {
                    throw new DivideByZeroException($"Координата {i} делителя равна нулю.");
                }
            }

            return Combine(vector, (a, b) => a / b);
        }

        public double ScalarMultiply(IMathVector vector)
        {
            CheckSameDimensions(vector);

            double result = 0;
            for (int i = 0; i < Dimensions; i++)
            {
                result += coordinates[i] * vector[i];
            }

            return result;
        }

        public double CalcDistance(IMathVector vector)
        {
            CheckSameDimensions(vector);

            double sumOfSquares = 0;
            for (int i = 0; i < Dimensions; i++)
            {
                double difference = coordinates[i] - vector[i];
                sumOfSquares += difference * difference;
            }

            return Math.Sqrt(sumOfSquares);
        }

        public IEnumerator<double> GetEnumerator()
        {
            return ((IEnumerable<double>)coordinates).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            var parts = coordinates.Select(x => x.ToString(CultureInfo.InvariantCulture));
            return "(" + string.Join("; ", parts) + ")";
        }

        public static MathVector operator +(MathVector left, double number) => (MathVector)left.SumNumber(number);

        public static MathVector operator +(MathVector left, MathVector right) => (MathVector)left.Sum(right);

        public static MathVector operator -(MathVector left, double number) => (MathVector)left.SumNumber(-number);

        public static MathVector operator -(MathVector left, MathVector right) => (MathVector)left.Sum(right.MultiplyNumber(-1));

        public static MathVector operator *(MathVector left, double number) => (MathVector)left.MultiplyNumber(number);

        public static MathVector operator *(MathVector left, MathVector right) => (MathVector)left.Multiply(right);

        public static MathVector operator /(MathVector left, double number) => (MathVector)left.DivideNumber(number);

        public static MathVector operator /(MathVector left, MathVector right) => (MathVector)left.Divide(right);

        public static double operator %(MathVector left, MathVector right) => left.ScalarMultiply(right);

        private MathVector Transform(Func<double, double> operation)
        {
            return new MathVector(coordinates.Select(operation));
        }

        private MathVector Combine(IMathVector other, Func<double, double, double> operation)
        {
            CheckSameDimensions(other);

            var result = new double[Dimensions];
            for (int i = 0; i < Dimensions; i++)
            {
                result[i] = operation(coordinates[i], other[i]);
            }

            return new MathVector(result);
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= Dimensions)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Индекс {index} вне диапазона [0; {Dimensions - 1}].");
            }
        }

        private void CheckSameDimensions(IMathVector other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            if (other.Dimensions != Dimensions)
            {
                throw new ArgumentException($"Размерности векторов не совпадают: {Dimensions} и {other.Dimensions}.");
            }
        }
    }
}