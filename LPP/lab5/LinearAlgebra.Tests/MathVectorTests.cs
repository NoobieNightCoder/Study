using System;
using System.Collections.Generic;
using System.Linq;
using LinearAlgebra;
using NUnit.Framework;

namespace LinearAlgebra.Tests
{
    [TestFixture]
    public class MathVectorTests
    {
        private const double Delta = 1e-9;

        private static MathVector Create(params double[] values) => new MathVector(values);

        private static void AssertCoordinates(IMathVector actual, params double[] expected)
        {
            Assert.That(actual.Dimensions, Is.EqualTo(expected.Length));
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(actual[i], Is.EqualTo(expected[i]).Within(Delta));
            }
        }

        // ---------- Конструктор ---------- //

        [Test]
        public void Constructor_FromArray_CopiesCoordinates()
        {
            var vector = new MathVector(new double[] { 1, 2, 3 });

            AssertCoordinates(vector, 1, 2, 3);
        }

        [Test]
        public void Constructor_FromList_CopiesCoordinates()
        {
            var vector = new MathVector(new List<double> { 1, 2, 3 });

            AssertCoordinates(vector, 1, 2, 3);
        }

        [Test]
        public void Constructor_FromAnotherVector_CopiesCoordinates()
        {
            var vector = new MathVector(Create(1, 2, 3));

            AssertCoordinates(vector, 1, 2, 3);
        }

        [Test]
        public void Constructor_SingleElement_CreatesOneDimensionalVector()
        {
            var vector = Create(7);

            Assert.That(vector.Dimensions, Is.EqualTo(1));
        }

        [Test]
        public void Constructor_SourceArrayChangedAfterCreation_VectorIsNotAffected()
        {
            var source = new double[] { 1, 2, 3 };
            var vector = new MathVector(source);

            source[0] = 100;

            Assert.That(vector[0], Is.EqualTo(1));
        }

        [Test]
        public void Constructor_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new MathVector(null));
        }

        [Test]
        public void Constructor_EmptyArray_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new MathVector(new double[0]));
        }

        // ---------- Размерность ---------- //

        [Test]
        public void Dimensions_ThreeCoordinates_ReturnsThree()
        {
            Assert.That(Create(1, 2, 3).Dimensions, Is.EqualTo(3));
        }

        // ---------- Индексатор ---------- //

        [Test]
        public void Indexer_FirstIndex_ReturnsFirstCoordinate()
        {
            Assert.That(Create(5, 6, 7)[0], Is.EqualTo(5));
        }

        [Test]
        public void Indexer_LastIndex_ReturnsLastCoordinate()
        {
            Assert.That(Create(5, 6, 7)[2], Is.EqualTo(7));
        }

        [Test]
        public void Indexer_NegativeIndex_ThrowsArgumentOutOfRangeException()
        {
            var vector = Create(5, 6, 7);

            Assert.Throws<ArgumentOutOfRangeException>(() => { var x = vector[-1]; });
        }

        [Test]
        public void Indexer_IndexEqualToDimensions_ThrowsArgumentOutOfRangeException()
        {
            var vector = Create(5, 6, 7);

            Assert.Throws<ArgumentOutOfRangeException>(() => { var x = vector[3]; });
        }

        [Test]
        public void IndexerSet_ValidIndex_ChangesCoordinate()
        {
            var vector = Create(1, 2, 3);

            vector[1] = 20;

            Assert.That(vector[1], Is.EqualTo(20));
        }

        [Test]
        public void IndexerSet_IndexOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            var vector = Create(1, 2, 3);

            Assert.Throws<ArgumentOutOfRangeException>(() => vector[3] = 1);
        }

        // ---------- Длина ---------- //

        [Test]
        public void Length_ThreeFourVector_ReturnsFive()
        {
            Assert.That(Create(3, 4).Length, Is.EqualTo(5).Within(Delta));
        }

        [Test]
        public void Length_ZeroVector_ReturnsZero()
        {
            Assert.That(Create(0, 0, 0).Length, Is.EqualTo(0).Within(Delta));
        }

        [Test]
        public void Length_NegativeCoordinates_ReturnsPositiveLength()
        {
            Assert.That(Create(-3, -4).Length, Is.EqualTo(5).Within(Delta));
        }

        // ---------- SumNumber ---------- //

        [Test]
        public void SumNumber_PositiveNumber_AddsToEachCoordinate()
        {
            AssertCoordinates(Create(1, 2, 3).SumNumber(10), 11, 12, 13);
        }

        [Test]
        public void SumNumber_Zero_ReturnsEqualVector()
        {
            AssertCoordinates(Create(1, 2, 3).SumNumber(0), 1, 2, 3);
        }

        [Test]
        public void SumNumber_NegativeNumber_SubtractsFromEachCoordinate()
        {
            AssertCoordinates(Create(1, 2, 3).SumNumber(-1), 0, 1, 2);
        }

        [Test]
        public void SumNumber_Called_DoesNotChangeOriginalAndReturnsNewObject()
        {
            var original = Create(1, 2, 3);

            var result = original.SumNumber(10);

            AssertCoordinates(original, 1, 2, 3);
            Assert.That(result, Is.Not.SameAs(original));
        }

        // ---------- MultiplyNumber ---------- //

        [Test]
        public void MultiplyNumber_PositiveNumber_MultipliesEachCoordinate()
        {
            AssertCoordinates(Create(1, 2, 3).MultiplyNumber(2), 2, 4, 6);
        }

        [Test]
        public void MultiplyNumber_Zero_ReturnsZeroVector()
        {
            AssertCoordinates(Create(1, 2, 3).MultiplyNumber(0), 0, 0, 0);
        }

        [Test]
        public void MultiplyNumber_NegativeNumber_ChangesSigns()
        {
            AssertCoordinates(Create(1, -2, 3).MultiplyNumber(-1), -1, 2, -3);
        }

        // ---------- DivideNumber ---------- //

        [Test]
        public void DivideNumber_NonZeroNumber_DividesEachCoordinate()
        {
            AssertCoordinates(Create(2, 4, 6).DivideNumber(2), 1, 2, 3);
        }

        [Test]
        public void DivideNumber_Zero_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => Create(1, 2, 3).DivideNumber(0));
        }

        // ---------- Sum ---------- //

        [Test]
        public void Sum_SameDimensions_AddsCoordinatesPairwise()
        {
            AssertCoordinates(Create(1, 2, 3).Sum(Create(4, 5, 6)), 5, 7, 9);
        }

        [Test]
        public void Sum_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Create(1, 2, 3).Sum(Create(1, 2)));
        }

        [Test]
        public void Sum_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Create(1, 2, 3).Sum(null));
        }

        [Test]
        public void Sum_Called_DoesNotChangeOriginalVectors()
        {
            var first = Create(1, 2, 3);
            var second = Create(4, 5, 6);

            first.Sum(second);

            AssertCoordinates(first, 1, 2, 3);
            AssertCoordinates(second, 4, 5, 6);
        }

        // ---------- Multiply ---------- //

        [Test]
        public void Multiply_SameDimensions_MultipliesCoordinatesPairwise()
        {
            AssertCoordinates(Create(1, 2, 3).Multiply(Create(4, 5, 6)), 4, 10, 18);
        }

        [Test]
        public void Multiply_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Create(1, 2, 3).Multiply(Create(1, 2)));
        }

        [Test]
        public void Multiply_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Create(1, 2, 3).Multiply(null));
        }

        // ---------- Divide ---------- //

        [Test]
        public void Divide_SameDimensionsNoZeros_DividesCoordinatesPairwise()
        {
            AssertCoordinates(Create(4, 10, 18).Divide(Create(4, 5, 6)), 1, 2, 3);
        }

        [Test]
        public void Divide_DivisorContainsZero_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => Create(1, 2, 3).Divide(Create(1, 0, 1)));
        }

        [Test]
        public void Divide_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Create(1, 2, 3).Divide(Create(1, 2)));
        }

        [Test]
        public void Divide_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Create(1, 2, 3).Divide(null));
        }

        // ---------- ScalarMultiply ---------- //

        [Test]
        public void ScalarMultiply_SameDimensions_ReturnsSumOfProducts()
        {
            Assert.That(Create(1, 2, 3).ScalarMultiply(Create(4, 5, 6)), Is.EqualTo(32).Within(Delta));
        }

        [Test]
        public void ScalarMultiply_PerpendicularVectors_ReturnsZero()
        {
            Assert.That(Create(1, 0).ScalarMultiply(Create(0, 1)), Is.EqualTo(0).Within(Delta));
        }

        [Test]
        public void ScalarMultiply_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Create(1, 2, 3).ScalarMultiply(Create(1, 2)));
        }

        [Test]
        public void ScalarMultiply_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Create(1, 2, 3).ScalarMultiply(null));
        }

        // ---------- CalcDistance ---------- //

        [Test]
        public void CalcDistance_DifferentVectors_ReturnsEuclideanDistance()
        {
            Assert.That(Create(0, 0).CalcDistance(Create(3, 4)), Is.EqualTo(5).Within(Delta));
        }

        [Test]
        public void CalcDistance_IdenticalVectors_ReturnsZero()
        {
            Assert.That(Create(1, 2, 3).CalcDistance(Create(1, 2, 3)), Is.EqualTo(0).Within(Delta));
        }

        [Test]
        public void CalcDistance_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Create(1, 2, 3).CalcDistance(Create(1, 2)));
        }

        [Test]
        public void CalcDistance_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Create(1, 2, 3).CalcDistance(null));
        }

        // ---------- Операторы ---------- //

        [Test]
        public void OperatorPlus_VectorAndNumber_AddsNumberToEachCoordinate()
        {
            AssertCoordinates(Create(1, 2, 3) + 1, 2, 3, 4);
        }

        [Test]
        public void OperatorPlus_TwoVectors_AddsCoordinatesPairwise()
        {
            AssertCoordinates(Create(1, 2, 3) + Create(4, 5, 6), 5, 7, 9);
        }

        [Test]
        public void OperatorPlus_ChainOfVectors_ReturnsTotalSum()
        {
            AssertCoordinates(Create(1, 1) + Create(2, 2) + Create(3, 3), 6, 6);
        }

        [Test]
        public void OperatorPlus_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { var x = Create(1, 2, 3) + Create(1, 2); });
        }

        [Test]
        public void OperatorMinus_VectorAndNumber_SubtractsNumberFromEachCoordinate()
        {
            AssertCoordinates(Create(5, 6, 7) - 1, 4, 5, 6);
        }

        [Test]
        public void OperatorMinus_TwoVectors_SubtractsCoordinatesPairwise()
        {
            AssertCoordinates(Create(5, 7, 9) - Create(4, 5, 6), 1, 2, 3);
        }

        [Test]
        public void OperatorMinus_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { var x = Create(1, 2, 3) - Create(1, 2); });
        }

        [Test]
        public void OperatorMultiply_VectorAndNumber_MultipliesEachCoordinate()
        {
            AssertCoordinates(Create(1, 2, 3) * 2, 2, 4, 6);
        }

        [Test]
        public void OperatorMultiply_TwoVectors_MultipliesCoordinatesPairwise()
        {
            AssertCoordinates(Create(1, 2, 3) * Create(4, 5, 6), 4, 10, 18);
        }

        [Test]
        public void OperatorMultiply_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { var x = Create(1, 2, 3) * Create(1, 2); });
        }

        [Test]
        public void OperatorDivide_VectorAndNumber_DividesEachCoordinate()
        {
            AssertCoordinates(Create(2, 4, 6) / 2, 1, 2, 3);
        }

        [Test]
        public void OperatorDivide_VectorAndZero_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => { var x = Create(1, 2, 3) / 0; });
        }

        [Test]
        public void OperatorDivide_TwoVectors_DividesCoordinatesPairwise()
        {
            AssertCoordinates(Create(4, 10, 18) / Create(4, 5, 6), 1, 2, 3);
        }

        [Test]
        public void OperatorDivide_VectorWithZeroDivisor_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => { var x = Create(1, 2, 3) / Create(1, 0, 1); });
        }

        [Test]
        public void OperatorPercent_TwoVectors_ReturnsScalarProduct()
        {
            Assert.That(Create(1, 2, 3) % Create(4, 5, 6), Is.EqualTo(32).Within(Delta));
        }

        [Test]
        public void OperatorPercent_DifferentDimensions_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { var x = Create(1, 2, 3) % Create(1, 2); });
        }

        // ---------- Перебор и ToString ---------- //

        [Test]
        public void GetEnumerator_Foreach_ReturnsCoordinatesInOrder()
        {
            var result = Create(1, 2, 3).ToList();

            Assert.That(result, Is.EqualTo(new[] { 1.0, 2.0, 3.0 }));
        }

        [Test]
        public void ToString_ThreeCoordinates_ReturnsFormattedString()
        {
            Assert.That(Create(1, 2.5, 3).ToString(), Is.EqualTo("(1; 2.5; 3)"));
        }
    }
}