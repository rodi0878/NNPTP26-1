using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests.Mathematics
{
    [TestClass]
    public class ComplexNumberTests
    {
        private const double Delta = 1e-12;

        [TestMethod]
        public void Add_ReturnsSumOfParts()
        {
            var a = new ComplexNumber(10, 20);
            var b = new ComplexNumber(1, 2);

            Assert.AreEqual(new ComplexNumber(11, 22), a.Add(b));
        }

        [TestMethod]
        public void Add_Zero_ReturnsSameNumber()
        {
            var a = new ComplexNumber(1, -1);

            Assert.AreEqual(new ComplexNumber(1, -1), a.Add(ComplexNumber.Zero));
        }

        [TestMethod]
        public void Subtract_ReturnsDifferenceOfParts()
        {
            var a = new ComplexNumber(10, 20);
            var b = new ComplexNumber(1, 2);

            Assert.AreEqual(new ComplexNumber(9, 18), a.Subtract(b));
        }

        [TestMethod]
        public void Multiply_UsesImaginaryUnitSquaredEqualToMinusOne()
        {
            var a = new ComplexNumber(1, 2);
            var b = new ComplexNumber(3, 4);

            // (1 + 2i)(3 + 4i) = 3 + 4i + 6i + 8i^2 = -5 + 10i
            Assert.AreEqual(new ComplexNumber(-5, 10), a.Multiply(b));
        }

        [TestMethod]
        public void Multiply_ImaginaryUnitByItself_ReturnsMinusOne()
        {
            var i = new ComplexNumber(0, 1);

            Assert.AreEqual(new ComplexNumber(-1, 0), i.Multiply(i));
        }

        [TestMethod]
        public void Divide_IsInverseOfMultiply()
        {
            var a = new ComplexNumber(-5, 10);
            var b = new ComplexNumber(3, 4);

            ComplexNumber result = a.Divide(b);

            Assert.AreEqual(1, result.Real, Delta);
            Assert.AreEqual(2, result.Imaginary, Delta);
        }

        [TestMethod]
        public void Divide_ByZero_ReturnsNaN()
        {
            ComplexNumber result = ComplexNumber.One.Divide(ComplexNumber.Zero);

            Assert.IsTrue(double.IsNaN(result.Real));
        }

        [TestMethod]
        public void Operators_DelegateToArithmeticMethods()
        {
            var a = new ComplexNumber(1, 2);
            var b = new ComplexNumber(3, 4);

            Assert.AreEqual(a.Add(b), a + b);
            Assert.AreEqual(a.Subtract(b), a - b);
            Assert.AreEqual(a.Multiply(b), a * b);
            Assert.AreEqual(a.Divide(b), a / b);
        }

        [TestMethod]
        public void Conjugate_NegatesImaginaryPart()
        {
            Assert.AreEqual(new ComplexNumber(3, -4), new ComplexNumber(3, 4).Conjugate());
        }

        [TestMethod]
        public void Magnitude_ReturnsDistanceFromOrigin()
        {
            var number = new ComplexNumber(3, 4);

            Assert.AreEqual(25, number.SquaredMagnitude, Delta);
            Assert.AreEqual(5, number.Magnitude, Delta);
        }

        [DataTestMethod]
        [DataRow(1, 0, 0)]
        [DataRow(1, 1, Math.PI / 4)]
        [DataRow(1, -1, -Math.PI / 4)]
        [DataRow(0, 1, Math.PI / 2)]
        public void GetAngleInRadians_ReturnsArcTangentOfPartsRatio(double real, double imaginary, double expected)
        {
            Assert.AreEqual(expected, new ComplexNumber(real, imaginary).GetAngleInRadians(), Delta);
        }

        [TestMethod]
        public void GetAngleInRadians_DoesNotDistinguishOppositeQuadrants()
        {
            Assert.AreEqual(
                new ComplexNumber(1, 1).GetAngleInRadians(),
                new ComplexNumber(-1, -1).GetAngleInRadians(),
                Delta);
        }

        [TestMethod]
        public void Equals_ComparesBothParts()
        {
            var number = new ComplexNumber(1, 2);

            Assert.IsTrue(number == new ComplexNumber(1, 2));
            Assert.IsTrue(number != new ComplexNumber(1, 3));
            Assert.IsTrue(number != new ComplexNumber(2, 2));
            Assert.IsFalse(number.Equals("(1 + 2i)"));
        }

        [TestMethod]
        public void GetHashCode_IsEqualForEqualNumbers()
        {
            Assert.AreEqual(new ComplexNumber(1, 2).GetHashCode(), new ComplexNumber(1, 2).GetHashCode());
        }

        [DataTestMethod]
        [DataRow(10, 20, "(10 + 20i)")]
        [DataRow(1, 2, "(1 + 2i)")]
        [DataRow(1, -1, "(1 + -1i)")]
        [DataRow(0, 0, "(0 + 0i)")]
        public void ToString_ReturnsAlgebraicForm(double real, double imaginary, string expected)
        {
            Assert.AreEqual(expected, new ComplexNumber(real, imaginary).ToString());
        }
    }
}
