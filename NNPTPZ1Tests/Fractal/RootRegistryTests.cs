using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Fractal;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Tests.Fractal
{
    [TestClass]
    public class RootRegistryTests
    {
        [TestMethod]
        public void GetRootIndex_NewRoot_ReturnsNumberOfKnownRoots()
        {
            var registry = new RootRegistry();

            Assert.AreEqual(1, registry.GetRootIndex(new ComplexNumber(-1, 0)));
            Assert.AreEqual(2, registry.GetRootIndex(new ComplexNumber(0.5, 0.866)));
            Assert.AreEqual(3, registry.GetRootIndex(new ComplexNumber(0.5, -0.866)));
            Assert.AreEqual(3, registry.Roots.Count);
        }

        [TestMethod]
        public void GetRootIndex_CloseApproximation_ReturnsPositionOfKnownRoot()
        {
            var registry = new RootRegistry();
            registry.GetRootIndex(new ComplexNumber(-1, 0));
            registry.GetRootIndex(new ComplexNumber(0.5, 0.866));

            int index = registry.GetRootIndex(new ComplexNumber(0.55, 0.85));

            Assert.AreEqual(1, index);
            Assert.AreEqual(2, registry.Roots.Count);
        }

        [TestMethod]
        public void GetRootIndex_ApproximationMatchingMoreRoots_ReturnsLastOfThem()
        {
            var registry = new RootRegistry();
            registry.GetRootIndex(new ComplexNumber(0, 0));
            registry.GetRootIndex(new ComplexNumber(0.15, 0));

            int index = registry.GetRootIndex(new ComplexNumber(0.075, 0));

            Assert.AreEqual(1, index);
        }

        [TestMethod]
        public void GetRootIndex_ApproximationOutsideTolerance_RegistersNewRoot()
        {
            var registry = new RootRegistry();
            registry.GetRootIndex(ComplexNumber.Zero);

            registry.GetRootIndex(new ComplexNumber(0.2, 0));

            Assert.AreEqual(2, registry.Roots.Count);
        }
    }
}
