using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Assigns each root a color from a palette and darkens it according to the number of iterations,
    /// so slowly converging points are darker.
    /// </summary>
    public class ShadedRootColorizer : IRootColorizer
    {
        public const int DarkeningPerIteration = 2;

        public static readonly IReadOnlyList<Color> DefaultPalette = new[]
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange,
            Color.Fuchsia, Color.Gold, Color.Cyan, Color.Magenta
        };

        private readonly Color[] palette;

        public ShadedRootColorizer()
            : this(DefaultPalette)
        {
        }

        public ShadedRootColorizer(IEnumerable<Color> palette)
        {
            if (palette == null)
            {
                throw new ArgumentNullException(nameof(palette));
            }

            this.palette = palette.ToArray();
            if (this.palette.Length == 0)
            {
                throw new ArgumentException("Palette must contain at least one color.", nameof(palette));
            }
        }

        public Color GetColor(int rootIndex, int iterations)
        {
            Color baseColor = palette[rootIndex % palette.Length];
            int darkening = iterations * DarkeningPerIteration;

            return Color.FromArgb(
                Darken(baseColor.R, darkening),
                Darken(baseColor.G, darkening),
                Darken(baseColor.B, darkening));
        }

        private static int Darken(int colorComponent, int amount) =>
            Math.Min(Math.Max(0, colorComponent - amount), byte.MaxValue);
    }
}
