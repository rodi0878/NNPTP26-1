using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Fractal;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests.Fractal
{
    [TestClass]
    public class ComplexPlaneAreaTests
    {
        [TestMethod]
        public void PixelToPoint_TopLeftPixel_ReturnsMinimalCorner()
        {
            var area = new ComplexPlaneArea(-4, 4, -2, 2);

            Assert.AreEqual(new ComplexNumber(-4, -2), area.PixelToPoint(0, 0, 100, 50));
        }

        [TestMethod]
        public void PixelToPoint_MapsColumnToRealAndRowToImaginaryAxis()
        {
            var area = new ComplexPlaneArea(-4, 4, -2, 2);

            // real step = 8 / 100 = 0.08, imaginary step = 4 / 50 = 0.08
            ComplexNumber point = area.PixelToPoint(50, 25, 100, 50);

            Assert.AreEqual(0, point.Real, 1e-12);
            Assert.AreEqual(0, point.Imaginary, 1e-12);
        }

        [TestMethod]
        public void PixelToPoint_DifferentRanges_UsesIndependentSteps()
        {
            var area = new ComplexPlaneArea(0, 10, 0, 1);

            ComplexNumber point = area.PixelToPoint(1, 1, 10, 10);

            Assert.AreEqual(1, point.Real, 1e-12);
            Assert.AreEqual(0.1, point.Imaginary, 1e-6);
        }

        [TestMethod]
        public void PixelToPoint_MinimumGreaterThanMaximum_FlipsAxis()
        {
            var area = new ComplexPlaneArea(4, -4, -4, 4);

            ComplexNumber point = area.PixelToPoint(1, 0, 8, 8);

            Assert.AreEqual(3, point.Real, 1e-12);
        }
    }
}
