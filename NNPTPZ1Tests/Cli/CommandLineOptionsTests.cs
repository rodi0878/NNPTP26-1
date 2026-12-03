using System.Globalization;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Cli;

namespace NNPTPZ1.Tests.Cli
{
    [TestClass]
    public class CommandLineOptionsTests
    {
        private CultureInfo originalCulture;

        [TestInitialize]
        public void UseInvariantCulture()
        {
            originalCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        }

        [TestCleanup]
        public void RestoreCulture()
        {
            Thread.CurrentThread.CurrentCulture = originalCulture;
        }

        [TestMethod]
        public void Parse_ValidArguments_ReturnsOptions()
        {
            CommandLineOptions options = CommandLineOptions.Parse(
                new[] { "300", "300", "-4", "4", "-2.5", "2.5", "out.png" });

            Assert.AreEqual(300, options.Width);
            Assert.AreEqual(300, options.Height);
            Assert.AreEqual(-4, options.Area.MinReal);
            Assert.AreEqual(4, options.Area.MaxReal);
            Assert.AreEqual(-2.5, options.Area.MinImaginary);
            Assert.AreEqual(2.5, options.Area.MaxImaginary);
            Assert.AreEqual("out.png", options.OutputPath);
        }

        [TestMethod]
        public void Parse_UsesCurrentCulture()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("cs-CZ");

            CommandLineOptions options = CommandLineOptions.Parse(
                new[] { "300", "300", "-4", "4", "-2,5", "2,5", "out.png" });

            Assert.AreEqual(-2.5, options.Area.MinImaginary);
        }

        [TestMethod]
        public void Parse_Null_Throws()
        {
            Assert.ThrowsException<CommandLineException>(() => CommandLineOptions.Parse(null));
        }

        [DataTestMethod]
        [DataRow(new string[0])]
        [DataRow(new[] { "300", "300", "-4", "4", "-4", "4" })]
        public void Parse_WrongArgumentCount_Throws(string[] args)
        {
            Assert.ThrowsException<CommandLineException>(() => CommandLineOptions.Parse(args));
        }

        [DataTestMethod]
        [DataRow("abc", "300")]
        [DataRow("0", "300")]
        [DataRow("300", "-1")]
        [DataRow("300", "1.5")]
        public void Parse_InvalidImageSize_Throws(string width, string height)
        {
            Assert.ThrowsException<CommandLineException>(
                () => CommandLineOptions.Parse(new[] { width, height, "-4", "4", "-4", "4", "out.png" }));
        }

        [TestMethod]
        public void Parse_InvalidNumber_Throws()
        {
            Assert.ThrowsException<CommandLineException>(
                () => CommandLineOptions.Parse(new[] { "300", "300", "x", "4", "-4", "4", "out.png" }));
        }

        [TestMethod]
        public void Parse_NonSquareImage_Throws()
        {
            Assert.ThrowsException<CommandLineException>(
                () => CommandLineOptions.Parse(new[] { "300", "200", "-4", "4", "-4", "4", "out.png" }));
        }

        [TestMethod]
        public void Parse_ExtraArguments_AreIgnored()
        {
            CommandLineOptions options = CommandLineOptions.Parse(
                new[] { "300", "300", "-4", "4", "-4", "4", "out.png", "extra" });

            Assert.AreEqual("out.png", options.OutputPath);
        }

        [TestMethod]
        public void Parse_MinimumGreaterThanMaximum_IsAccepted()
        {
            CommandLineOptions options = CommandLineOptions.Parse(
                new[] { "300", "300", "4", "-4", "-4", "4", "out.png" });

            Assert.AreEqual(4, options.Area.MinReal);
            Assert.AreEqual(-4, options.Area.MaxReal);
        }
    }
}
