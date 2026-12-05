using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NNPTPZ1.Tests
{
    [TestClass]
    public class FractalSettingsTests
    {
        [TestMethod]
        public void Parse_ValidArguments_ReturnsSettings()
        {
            string[] args = { "800", "600", "-1.5", "1.5", "-1", "1", "out.png" };

            FractalSettings settings = FractalSettings.Parse(args);

            Assert.AreEqual(800, settings.Width);
            Assert.AreEqual(600, settings.Height);
            Assert.AreEqual(-1.5, settings.XMin);
            Assert.AreEqual(1.5, settings.XMax);
            Assert.AreEqual(-1, settings.YMin);
            Assert.AreEqual(1, settings.YMax);
            Assert.AreEqual("out.png", settings.OutputPath);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Parse_MissingArguments_Throws()
        {
            FractalSettings.Parse(new[] { "800", "600" });
        }
    }
}
