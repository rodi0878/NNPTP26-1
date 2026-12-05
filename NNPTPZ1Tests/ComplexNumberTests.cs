using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NNPTPZ1.Mathematics.Tests
{
    [TestClass]
    public class ComplexNumberTests
    {
        private const double Delta = 1e-9;

        [TestMethod]
        public void Add_ReturnsSumOfParts()
        {
            ComplexNumber a = new ComplexNumber(10, 20);
            ComplexNumber b = new ComplexNumber(1, 2);

            Assert.AreEqual(new ComplexNumber(11, 22), a.Add(b));
        }

        [TestMethod]
        public void Add_Zero_ReturnsSameNumber()
        {
            ComplexNumber a = new ComplexNumber(1, -1);

            Assert.AreEqual(new ComplexNumber(1, -1), a.Add(ComplexNumber.Zero));
        }

        [TestMethod]
        public void Subtract_ReturnsDifferenceOfParts()
        {
            ComplexNumber a = new ComplexNumber(10, 20);
            ComplexNumber b = new ComplexNumber(1, 2);

            Assert.AreEqual(new ComplexNumber(9, 18), a.Subtract(b));
        }

        [TestMethod]
        public void Multiply_ReturnsProduct()
        {
            // (1 + 2i)(3 + 4i) = 3 + 4i + 6i - 8 = -5 + 10i
            ComplexNumber a = new ComplexNumber(1, 2);
            ComplexNumber b = new ComplexNumber(3, 4);

            Assert.AreEqual(new ComplexNumber(-5, 10), a.Multiply(b));
        }

        [TestMethod]
        public void Divide_ReturnsQuotient()
        {
            ComplexNumber a = new ComplexNumber(-5, 10);
            ComplexNumber b = new ComplexNumber(3, 4);

            ComplexNumber result = a.Divide(b);

            Assert.AreEqual(1, result.Real, Delta);
            Assert.AreEqual(2, result.Imaginary, Delta);
        }

        [TestMethod]
        public void GetMagnitude_ReturnsDistanceFromOrigin()
        {
            Assert.AreEqual(5, new ComplexNumber(3, 4).GetMagnitude(), Delta);
        }

        [TestMethod]
        public void GetAngleInRadians_WorksInAllQuadrants()
        {
            Assert.AreEqual(Math.PI / 4, new ComplexNumber(1, 1).GetAngleInRadians(), Delta);
            Assert.AreEqual(3 * Math.PI / 4, new ComplexNumber(-1, 1).GetAngleInRadians(), Delta);
        }

        [TestMethod]
        public void Equals_SameValues_HaveSameHashCode()
        {
            ComplexNumber a = new ComplexNumber(1, 2);
            ComplexNumber b = new ComplexNumber(1, 2);

            Assert.IsTrue(a.Equals(b));
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }

        [TestMethod]
        public void ToString_ReturnsReadableForm()
        {
            Assert.AreEqual("(10 + 20i)", new ComplexNumber(10, 20).ToString());
            Assert.AreEqual("(1 + -1i)", new ComplexNumber(1, -1).ToString());
            Assert.AreEqual("(0 + 0i)", ComplexNumber.Zero.ToString());
        }
    }
}
