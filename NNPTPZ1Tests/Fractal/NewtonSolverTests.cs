using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Fractal;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests.Fractal
{
    [TestClass]
    public class NewtonSolverTests
    {
        private const double Delta = 1e-6;

        /// <summary>
        /// 1 + x^3 with roots -1 and 1/2 +- (sqrt(3)/2)i.
        /// </summary>
        private static NewtonSolver CreateSolverForOnePlusXCubed() =>
            new NewtonSolver(new Polynomial(ComplexNumber.One, ComplexNumber.Zero, ComplexNumber.Zero, ComplexNumber.One));

        [TestMethod]
        public void FindRoot_StartNearRealRoot_ConvergesToMinusOne()
        {
            NewtonResult result = CreateSolverForOnePlusXCubed().FindRoot(new ComplexNumber(-2, 0.1));

            Assert.AreEqual(-1, result.Root.Real, Delta);
            Assert.AreEqual(0, result.Root.Imaginary, Delta);
        }

        [TestMethod]
        public void FindRoot_StartNearComplexRoot_ConvergesToThatRoot()
        {
            NewtonResult result = CreateSolverForOnePlusXCubed().FindRoot(new ComplexNumber(1, 1));

            Assert.AreEqual(0.5, result.Root.Real, Delta);
            Assert.AreEqual(Math.Sqrt(3) / 2, result.Root.Imaginary, Delta);
        }

        [TestMethod]
        public void FindRoot_ExactRoot_StopsAfterRequiredConvergedSteps()
        {
            NewtonResult result = CreateSolverForOnePlusXCubed().FindRoot(new ComplexNumber(-1, 0.0001));

            Assert.AreEqual(NewtonSolver.RequiredConvergedSteps, result.Iterations);
        }

        [TestMethod]
        public void FindRoot_DistantStart_NeedsMoreIterations()
        {
            NewtonResult result = CreateSolverForOnePlusXCubed().FindRoot(new ComplexNumber(100, 100));

            Assert.IsTrue(result.Iterations > NewtonSolver.RequiredConvergedSteps);
        }

        [TestMethod]
        public void FindRoot_StartAtOrigin_DoesNotFailOnZeroDerivative()
        {
            NewtonResult result = CreateSolverForOnePlusXCubed().FindRoot(ComplexNumber.Zero);

            Assert.IsFalse(double.IsNaN(result.Root.Real));
            Assert.IsFalse(double.IsNaN(result.Root.Imaginary));
        }

        [TestMethod]
        public void FindRoot_PolynomialChangedAfterCreation_UsesOriginalPolynomial()
        {
            var polynomial = new Polynomial(ComplexNumber.One, ComplexNumber.One);
            var solver = new NewtonSolver(polynomial);

            polynomial.Add(ComplexNumber.One);
            NewtonResult result = solver.FindRoot(new ComplexNumber(5, 5));

            Assert.AreEqual(-1, result.Root.Real, Delta);
        }

        [TestMethod]
        public void Constructor_NullPolynomial_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new NewtonSolver(null));
        }
    }
}
