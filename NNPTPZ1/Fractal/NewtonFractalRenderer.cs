using System;
using System.Drawing;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Renders a Newton fractal: every pixel is colored according to the root
    /// to which Newton's method converges when started from the corresponding point.
    /// See more at: https://en.wikipedia.org/wiki/Newton_fractal
    /// </summary>
    public class NewtonFractalRenderer
    {
        private readonly NewtonSolver solver;
        private readonly IRootColorizer colorizer;

        public NewtonFractalRenderer(NewtonSolver solver, IRootColorizer colorizer)
        {
            this.solver = solver ?? throw new ArgumentNullException(nameof(solver));
            this.colorizer = colorizer ?? throw new ArgumentNullException(nameof(colorizer));
        }

        public Bitmap Render(int width, int height, ComplexPlaneArea area)
        {
            if (area == null)
            {
                throw new ArgumentNullException(nameof(area));
            }

            var bitmap = new Bitmap(width, height);
            var roots = new RootRegistry();

            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    NewtonResult result = solver.FindRoot(area.PixelToPoint(column, row, width, height));
                    int rootIndex = roots.GetRootIndex(result.Root);
                    bitmap.SetPixel(column, row, colorizer.GetColor(rootIndex, result.Iterations));
                }
            }

            return bitmap;
        }
    }
}
