using System;
using System.Drawing;
using NNPTPZ1.Cli;
using NNPTPZ1.Fractal;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    /// <summary>
    /// Generates an image of the Newton fractal of the polynomial <c>x^3 + 1</c>.
    /// </summary>
    public static class Program
    {
        private const int SuccessExitCode = 0;
        private const int InvalidArgumentsExitCode = 1;

        public static int Main(string[] args)
        {
            CommandLineOptions options;
            try
            {
                options = CommandLineOptions.Parse(args);
            }
            catch (CommandLineException exception)
            {
                Console.Error.WriteLine(exception.Message);
                Console.Error.WriteLine(CommandLineOptions.Usage);
                return InvalidArgumentsExitCode;
            }

            Polynomial polynomial = CreatePolynomial();
            Console.WriteLine(polynomial);
            Console.WriteLine(polynomial.Derive());

            var renderer = new NewtonFractalRenderer(new NewtonSolver(polynomial), new ShadedRootColorizer());
            using (Bitmap image = renderer.Render(options.Width, options.Height, options.Area))
            {
                image.Save(options.OutputPath);
            }

            return SuccessExitCode;
        }

        /// <summary>
        /// Creates the polynomial <c>1 + x^3</c>.
        /// </summary>
        private static Polynomial CreatePolynomial() =>
            new Polynomial(ComplexNumber.One, ComplexNumber.Zero, ComplexNumber.Zero, ComplexNumber.One);
    }
}
