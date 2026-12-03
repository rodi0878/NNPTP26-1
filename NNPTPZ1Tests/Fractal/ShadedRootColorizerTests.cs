using System;
using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Fractal;

namespace NNPTPZ1.Tests.Fractal
{
    [TestClass]
    public class ShadedRootColorizerTests
    {
        [TestMethod]
        public void GetColor_ZeroIterations_ReturnsPaletteColor()
        {
            var colorizer = new ShadedRootColorizer(new[] { Color.FromArgb(10, 20, 30), Color.FromArgb(40, 50, 60) });

            Assert.AreEqual(Color.FromArgb(40, 50, 60), colorizer.GetColor(1, 0));
        }

        [TestMethod]
        public void GetColor_RootIndexBeyondPalette_WrapsAround()
        {
            var colorizer = new ShadedRootColorizer(new[] { Color.FromArgb(10, 20, 30), Color.FromArgb(40, 50, 60) });

            Assert.AreEqual(colorizer.GetColor(0, 0), colorizer.GetColor(2, 0));
        }

        [TestMethod]
        public void GetColor_DarkensColorByIterations()
        {
            var colorizer = new ShadedRootColorizer(new[] { Color.FromArgb(100, 150, 200) });

            Color color = colorizer.GetColor(0, 10);

            Assert.AreEqual(Color.FromArgb(80, 130, 180), color);
        }

        [TestMethod]
        public void GetColor_ManyIterations_ClampsToBlack()
        {
            var colorizer = new ShadedRootColorizer(new[] { Color.FromArgb(100, 150, 200) });

            Assert.AreEqual(Color.FromArgb(0, 0, 0), colorizer.GetColor(0, 1000));
        }

        [TestMethod]
        public void DefaultPalette_StartsWithRedBlueGreen()
        {
            var colorizer = new ShadedRootColorizer();

            Assert.AreEqual(Color.Red.ToArgb(), colorizer.GetColor(0, 0).ToArgb());
            Assert.AreEqual(Color.Blue.ToArgb(), colorizer.GetColor(1, 0).ToArgb());
            Assert.AreEqual(Color.Green.ToArgb(), colorizer.GetColor(2, 0).ToArgb());
        }

        [TestMethod]
        public void Constructor_EmptyPalette_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new ShadedRootColorizer(new Color[0]));
        }
    }
}
