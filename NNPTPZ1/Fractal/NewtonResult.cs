using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Result of <see cref="NewtonSolver.FindRoot"/>: the approximated root and the number of iterations needed.
    /// </summary>
    public readonly struct NewtonResult
    {
        public ComplexNumber Root { get; }

        public int Iterations { get; }

        public NewtonResult(ComplexNumber root, int iterations)
        {
            Root = root;
            Iterations = iterations;
        }
    }
}
