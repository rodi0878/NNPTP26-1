using System.Drawing;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Decides the color of a pixel according to the root its Newton iteration converged to.
    /// </summary>
    public interface IRootColorizer
    {
        Color GetColor(int rootIndex, int iterations);
    }
}
