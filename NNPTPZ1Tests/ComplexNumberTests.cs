using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Mathematics.Tests
{
    [TestClass]
    public class ComplexNumberTests
    {
        [TestMethod]
        public void AddReturnsSumOfComplexNumbers()
        {
            ComplexNumber a = new ComplexNumber { RealPart = 10, ImaginaryPart = 20 };
            ComplexNumber b = new ComplexNumber { RealPart = 1, ImaginaryPart = 2 };

            ComplexNumber actual = a.Add(b);

            ComplexNumber expected = new ComplexNumber { RealPart = 11, ImaginaryPart = 22 };
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void AddWithZeroReturnsSameNumber()
        {
            ComplexNumber a = new ComplexNumber { RealPart = 1, ImaginaryPart = -1 };

            ComplexNumber actual = a.Add(ComplexNumber.Zero);

            ComplexNumber expected = new ComplexNumber { RealPart = 1, ImaginaryPart = -1 };
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ToStringFormatsComplexNumber()
        {
            Assert.AreEqual("(10 + 20i)", new ComplexNumber { RealPart = 10, ImaginaryPart = 20 }.ToString());
            Assert.AreEqual("(1 + 2i)", new ComplexNumber { RealPart = 1, ImaginaryPart = 2 }.ToString());
            Assert.AreEqual("(1 + -1i)", new ComplexNumber { RealPart = 1, ImaginaryPart = -1 }.ToString());
            Assert.AreEqual("(0 + 0i)", ComplexNumber.Zero.ToString());
        }
    }
}
