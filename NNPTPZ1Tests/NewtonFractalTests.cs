using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests
{
    [TestClass]
    public class NewtonFractalTests
    {
        private const double Tolerance = 1e-6;

        // x^3 + 1, roots: -1, 1/2 +- (sqrt(3)/2)i
        private static Polynomial CreateCubic()
        {
            return new Polynomial(
                new ComplexNumber(1, 0),
                ComplexNumber.Zero,
                ComplexNumber.Zero,
                new ComplexNumber(1, 0));
        }

        [TestMethod]
        public void FindRoot_ConvergesToRealRoot()
        {
            NewtonFractal fractal = new NewtonFractal(CreateCubic());

            fractal.FindRoot(new ComplexNumber(-2, 0.0001), out ComplexNumber root);

            Assert.IsTrue(root.GetSquaredDistanceTo(new ComplexNumber(-1, 0)) < Tolerance);
        }

        [TestMethod]
        public void GetRootIndex_SameRoot_ReturnsSameIndex()
        {
            NewtonFractal fractal = new NewtonFractal(CreateCubic());

            int first = fractal.GetRootIndex(new ComplexNumber(-1, 0));
            int second = fractal.GetRootIndex(new ComplexNumber(0.5, 0.866));
            int firstAgain = fractal.GetRootIndex(new ComplexNumber(-1.01, 0));

            Assert.AreEqual(0, first);
            Assert.AreEqual(1, second);
            Assert.AreEqual(first, firstAgain);
        }

        [TestMethod]
        public void Render_NonSquareImage_FindsAllRoots()
        {
            NewtonFractal fractal = new NewtonFractal(CreateCubic());
            FractalSettings settings = new FractalSettings
            {
                Width = 40,
                Height = 20,
                XMin = -2,
                XMax = 2,
                YMin = -2,
                YMax = 2
            };

            using (Bitmap bitmap = fractal.Render(settings))
            {
                Assert.AreEqual(40, bitmap.Width);
                Assert.AreEqual(20, bitmap.Height);
            }

            Assert.AreEqual(3, fractal.FoundRoots.Count);
        }
    }
}
