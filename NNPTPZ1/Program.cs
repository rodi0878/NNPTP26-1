using System;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    /// <summary>
    /// This program produces Newton fractals.
    /// See more at: https://en.wikipedia.org/wiki/Newton_fractal
    /// </summary>
    internal class Program
    {
        private static void Main(string[] args)
        {
            FractalSettings settings;
            try
            {
                settings = FractalSettings.Parse(args);
            }
            catch (Exception exception) when (exception is ArgumentException || exception is FormatException)
            {
                Console.WriteLine(exception.Message);
                Console.WriteLine(FractalSettings.Usage);
                return;
            }

            // x^3 + 1
            Polynomial polynomial = new Polynomial(
                new ComplexNumber(1, 0),
                ComplexNumber.Zero,
                ComplexNumber.Zero,
                new ComplexNumber(1, 0));

            Console.WriteLine(polynomial);
            Console.WriteLine(polynomial.Derive());

            NewtonFractal fractal = new NewtonFractal(polynomial);
            using (Bitmap bitmap = fractal.Render(settings))
            {
                bitmap.Save(settings.OutputPath);
            }
        }
    }
}
