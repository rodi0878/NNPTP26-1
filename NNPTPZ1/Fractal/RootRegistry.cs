using System.Collections.Generic;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Remembers already found roots and assigns each distinct root a stable index.
    /// Two approximations closer than <see cref="SameRootSquaredDistance"/> are treated as the same root.
    /// </summary>
    public class RootRegistry
    {
        public const double SameRootSquaredDistance = 0.01;

        private readonly List<ComplexNumber> roots = new List<ComplexNumber>();

        public IReadOnlyList<ComplexNumber> Roots => roots.AsReadOnly();

        /// <summary>
        /// Returns the index of the last known root matching <paramref name="approximation"/>.
        /// An unknown approximation is registered as a new root and the returned value is
        /// the new number of known roots (i.e. its position + 1).
        /// </summary>
        public int GetRootIndex(ComplexNumber approximation)
        {
            int knownIndex = roots.FindLastIndex(root => IsSameRoot(root, approximation));
            if (knownIndex >= 0)
            {
                return knownIndex;
            }

            roots.Add(approximation);
            return roots.Count;
        }

        private static bool IsSameRoot(ComplexNumber first, ComplexNumber second) =>
            first.Subtract(second).SquaredMagnitude <= SameRootSquaredDistance;
    }
}
