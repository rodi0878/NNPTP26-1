using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Fractal;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests.Fractal
{
    [TestClass]
    public class NewtonFractalRendererTests
    {
        private static readonly Color[] RootColors = { Color.Red, Color.Blue, Color.Green, Color.Yellow };

        /// <summary>
        /// Test double that colors pixels only by the root index and records the requests.
        /// </summary>
        private class RootIndexColorizer : IRootColorizer
        {
            public List<int> RequestedRootIndexes { get; } = new List<int>();

            public Color GetColor(int rootIndex, int iterations)
            {
                RequestedRootIndexes.Add(rootIndex);
                return RootColors[rootIndex % RootColors.Length];
            }
        }

        private static NewtonFractalRenderer CreateRenderer(IRootColorizer colorizer) =>
            new NewtonFractalRenderer(
                new NewtonSolver(new Polynomial(ComplexNumber.One, ComplexNumber.Zero, ComplexNumber.Zero, ComplexNumber.One)),
                colorizer);

        [TestMethod]
        public void Render_CreatesImageOfRequestedSize()
        {
            using (Bitmap image = CreateRenderer(new RootIndexColorizer()).Render(30, 30, new ComplexPlaneArea(-2, 2, -2, 2)))
            {
                Assert.AreEqual(30, image.Width);
                Assert.AreEqual(30, image.Height);
            }
        }

        [TestMethod]
        public void Render_ColorsEveryPixelOnce()
        {
            var colorizer = new RootIndexColorizer();

            CreateRenderer(colorizer).Render(6, 6, new ComplexPlaneArea(-2, 2, -2, 2)).Dispose();

            Assert.AreEqual(6 * 6, colorizer.RequestedRootIndexes.Count);
        }

        [TestMethod]
        public void Render_FindsAllThreeRootsOfOnePlusXCubed()
        {
            var colorizer = new RootIndexColorizer();

            CreateRenderer(colorizer).Render(20, 20, new ComplexPlaneArea(-2, 2, -2, 2)).Dispose();

            CollectionAssert.IsSubsetOf(new[] { 0, 1, 2 }, colorizer.RequestedRootIndexes.Distinct().ToList());
        }

        [TestMethod]
        public void Render_AreaAroundSingleRoot_HasSingleColorExceptFirstPixel()
        {
            var area = new ComplexPlaneArea(-1.1, -0.9, -0.1, 0.1);

            using (Bitmap image = CreateRenderer(new RootIndexColorizer()).Render(10, 10, area))
            {
                // The first pixel registers the root, so it gets index 1 (see RootRegistry.GetRootIndex).
                Assert.AreEqual(RootColors[1].ToArgb(), image.GetPixel(0, 0).ToArgb());

                for (int row = 0; row < image.Height; row++)
                {
                    for (int column = row == 0 ? 1 : 0; column < image.Width; column++)
                    {
                        Assert.AreEqual(RootColors[0].ToArgb(), image.GetPixel(column, row).ToArgb());
                    }
                }
            }
        }

        [TestMethod]
        public void Constructor_NullDependencies_Throw()
        {
            var solver = new NewtonSolver(new Polynomial(ComplexNumber.One, ComplexNumber.One));

            Assert.ThrowsException<ArgumentNullException>(() => new NewtonFractalRenderer(null, new RootIndexColorizer()));
            Assert.ThrowsException<ArgumentNullException>(() => new NewtonFractalRenderer(solver, null));
        }
    }
}
