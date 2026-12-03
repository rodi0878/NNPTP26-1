using System;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Finds roots of a polynomial using Newton's method: <c>z(n+1) = z(n) - p(z(n)) / p'(z(n))</c>.
    /// </summary>
    public class NewtonSolver
    {
        /// <summary>
        /// The iteration stops after this many steps that were shorter than the convergence threshold.
        /// </summary>
        public const int RequiredConvergedSteps = 30;

        /// <summary>
        /// A step whose squared length is below this value is considered converged.
        /// </summary>
        public const double ConvergenceThreshold = 0.5;

        /// <summary>
        /// Value used instead of a zero real or imaginary part of the initial guess,
        /// because a start on an axis may hit a zero of the derivative (e.g. the origin for <c>x^3 + 1</c>).
        /// </summary>
        public const double ZeroComponentReplacement = 0.0001;

        private readonly Polynomial polynomial;
        private readonly Polynomial derivative;

        /// <summary>
        /// Creates a solver for a copy of <paramref name="polynomial"/>, so later changes
        /// of the polynomial cannot make it inconsistent with its derivative.
        /// </summary>
        public NewtonSolver(Polynomial polynomial)
        {
            if (polynomial == null)
            {
                throw new ArgumentNullException(nameof(polynomial));
            }

            this.polynomial = new Polynomial(polynomial.Coefficients);
            derivative = this.polynomial.Derive();
        }

        public NewtonResult FindRoot(ComplexNumber initialGuess)
        {
            ComplexNumber approximation = AvoidZeroComponents(initialGuess);
            int iterations = 0;
            int convergedSteps = 0;

            while (convergedSteps < RequiredConvergedSteps)
            {
                ComplexNumber step = polynomial.Evaluate(approximation).Divide(derivative.Evaluate(approximation));
                approximation = approximation.Subtract(step);
                iterations++;

                bool isLargeStep = step.SquaredMagnitude >= ConvergenceThreshold;
                if (!isLargeStep)
                {
                    convergedSteps++;
                }
            }

            return new NewtonResult(approximation, iterations);
        }

        private static ComplexNumber AvoidZeroComponents(ComplexNumber point)
        {
            double real = point.Real == 0 ? ZeroComponentReplacement : point.Real;
            double imaginary = point.Imaginary == 0 ? ZeroComponentReplacement : point.Imaginary;

            return new ComplexNumber(real, imaginary);
        }
    }
}
