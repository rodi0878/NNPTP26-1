using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests.Mathematics
{
    [TestClass]
    public class PolynomialTests
    {
        /// <summary>
        /// 1 + x^2
        /// </summary>
        private static Polynomial CreateOnePlusXSquared() =>
            new Polynomial(ComplexNumber.One, ComplexNumber.Zero, ComplexNumber.One);

        [DataTestMethod]
        [DataRow(0, 1)]
        [DataRow(1, 2)]
        [DataRow(2, 5)]
        public void Evaluate_RealArgument_ReturnsRealValue(double x, double expected)
        {
            ComplexNumber result = CreateOnePlusXSquared().Evaluate(new ComplexNumber(x, 0));

            Assert.AreEqual(new ComplexNumber(expected, 0), result);
        }

        [TestMethod]
        public void Evaluate_ImaginaryUnit_ReturnsRoot()
        {
            ComplexNumber result = CreateOnePlusXSquared().Evaluate(new ComplexNumber(0, 1));

            Assert.AreEqual(ComplexNumber.Zero, result);
        }

        [TestMethod]
        public void Evaluate_WithoutCoefficients_ReturnsZero()
        {
            Assert.AreEqual(ComplexNumber.Zero, new Polynomial().Evaluate(new ComplexNumber(3, 4)));
        }

        [TestMethod]
        public void Evaluate_RealNumber_IsSameAsComplexNumberWithZeroImaginaryPart()
        {
            Polynomial polynomial = CreateOnePlusXSquared();

            Assert.AreEqual(polynomial.Evaluate(new ComplexNumber(3, 0)), polynomial.Evaluate(3));
        }

        [TestMethod]
        public void Add_AppendsCoefficientOfNextDegree()
        {
            var polynomial = new Polynomial();
            polynomial.Add(ComplexNumber.One);
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(ComplexNumber.One);

            Assert.AreEqual(CreateOnePlusXSquared().ToString(), polynomial.ToString());
            Assert.AreEqual(new ComplexNumber(5, 0), polynomial.Evaluate(2));
        }

        [TestMethod]
        public void Derive_MultipliesCoefficientsByDegreeAndLowersDegree()
        {
            // 1 + 2x + 3x^2 + 4x^3  =>  2 + 6x + 12x^2
            var polynomial = new Polynomial(
                new ComplexNumber(1, 0),
                new ComplexNumber(2, 0),
                new ComplexNumber(3, 0),
                new ComplexNumber(4, 0));

            Polynomial derivative = polynomial.Derive();

            CollectionAssert.AreEqual(
                new[] { new ComplexNumber(2, 0), new ComplexNumber(6, 0), new ComplexNumber(12, 0) },
                derivative.Coefficients.ToList());
        }

        [TestMethod]
        public void Derive_ConstantPolynomial_ReturnsEmptyPolynomial()
        {
            Polynomial derivative = new Polynomial(new ComplexNumber(5, 0)).Derive();

            Assert.AreEqual(0, derivative.Coefficients.Count);
        }

        [TestMethod]
        public void Derive_DoesNotChangeOriginalPolynomial()
        {
            Polynomial polynomial = CreateOnePlusXSquared();

            polynomial.Derive();

            Assert.AreEqual(3, polynomial.Coefficients.Count);
        }

        [TestMethod]
        public void ToString_ListsTermsFromLowestDegree()
        {
            Assert.AreEqual("(1 + 0i) + (0 + 0i)x + (1 + 0i)xx", CreateOnePlusXSquared().ToString());
        }

        [TestMethod]
        public void Constructor_NullCoefficients_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Polynomial((ComplexNumber[])null));
        }
    }
}
