using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NNPTPZ1.Mathematics.Tests
{
    [TestClass]
    public class PolynomialTests
    {
        // x^2 + 1
        private static Polynomial CreateQuadratic()
        {
            return new Polynomial(
                new ComplexNumber(1, 0),
                ComplexNumber.Zero,
                new ComplexNumber(1, 0));
        }

        [TestMethod]
        public void Evaluate_ReturnsValueAtPoint()
        {
            Polynomial polynomial = CreateQuadratic();

            Assert.AreEqual(new ComplexNumber(1, 0), polynomial.Evaluate(ComplexNumber.Zero));
            Assert.AreEqual(new ComplexNumber(2, 0), polynomial.Evaluate(new ComplexNumber(1, 0)));
            Assert.AreEqual(new ComplexNumber(5, 0), polynomial.Evaluate(2));
        }

        [TestMethod]
        public void Evaluate_AtRoot_ReturnsZero()
        {
            Polynomial polynomial = CreateQuadratic();

            Assert.AreEqual(ComplexNumber.Zero, polynomial.Evaluate(new ComplexNumber(0, 1)));
        }

        [TestMethod]
        public void Derive_ReturnsDerivative()
        {
            // (x^2 + 1)' = 2x
            Polynomial derivative = CreateQuadratic().Derive();

            Assert.AreEqual(2, derivative.Coefficients.Count);
            Assert.AreEqual(ComplexNumber.Zero, derivative.Coefficients[0]);
            Assert.AreEqual(new ComplexNumber(2, 0), derivative.Coefficients[1]);
        }

        [TestMethod]
        public void ToString_ReturnsReadableForm()
        {
            Assert.AreEqual("(1 + 0i) + (0 + 0i)x + (1 + 0i)xx", CreateQuadratic().ToString());
        }
    }
}
