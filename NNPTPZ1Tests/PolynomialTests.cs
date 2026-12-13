using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Mathematics.Tests
{
    [TestClass]
    public class PolynomialTests
    {
        private static Polynomial CreatePolynomial()
        {
            Polynomial polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber { RealPart = 1 });
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(new ComplexNumber { RealPart = 1 });
            return polynomial;
        }

        [TestMethod]
        public void EvaluateReturnsValueAtGivenPoint()
        {
            Polynomial polynomial = CreatePolynomial();

            Assert.AreEqual(new ComplexNumber { RealPart = 1 }, polynomial.Evaluate(ComplexNumber.Zero));
            Assert.AreEqual(new ComplexNumber { RealPart = 2 }, polynomial.Evaluate(new ComplexNumber { RealPart = 1 }));
            Assert.AreEqual(new ComplexNumber { RealPart = 5 }, polynomial.Evaluate(new ComplexNumber { RealPart = 2 }));
        }

        [TestMethod]
        public void ToStringFormatsPolynomial()
        {
            Polynomial polynomial = CreatePolynomial();

            Assert.AreEqual("(1 + 0i) + (0 + 0i)x + (1 + 0i)xx", polynomial.ToString());
        }
    }
}
