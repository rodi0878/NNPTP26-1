using System;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    /// <summary>
    /// This program produces Newton fractals.
    /// </summary>
    class Program
    {
        private const string DefaultOutputPath = "../../../out.png";

        static void Main(string[] args)
        {
            int width = int.Parse(args[0]);
            int height = int.Parse(args[1]);
            double xMin = double.Parse(args[2]);
            double xMax = double.Parse(args[3]);
            double yMin = double.Parse(args[4]);
            double yMax = double.Parse(args[5]);
            string outputPath = args[6];

            Polynomial polynomial = CreateDefaultPolynomial();
            Console.WriteLine(polynomial);
            Console.WriteLine(polynomial.Derive());

            NewtonFractalGenerator generator = new NewtonFractalGenerator(polynomial);
            using (Bitmap image = generator.Generate(width, height, xMin, xMax, yMin, yMax))
            {
                image.Save(outputPath ?? DefaultOutputPath);
            }
        }

        /// <summary>
        /// Creates the default polynomial x^3 + 1.
        /// </summary>
        private static Polynomial CreateDefaultPolynomial()
        {
            Polynomial polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber { RealPart = 1 });
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(new ComplexNumber { RealPart = 1 });
            return polynomial;
        }
    }
}
