using System;
using System.Collections.Generic;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    /// <summary>
    /// Produces images of Newton fractals for a given polynomial.
    /// See more at: https://en.wikipedia.org/wiki/Newton_fractal
    /// </summary>
    public class NewtonFractalGenerator
    {
        private const int MaxIterations = 30;
        private const double ConvergenceThreshold = 0.5;
        private const double RootTolerance = 0.01;
        private const double CoordinateOffset = 0.0001;
        private const int ColorDarkeningStep = 2;

        private static readonly Color[] Colors =
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange,
            Color.Fuchsia, Color.Gold, Color.Cyan, Color.Magenta
        };

        private readonly Polynomial polynomial;
        private readonly Polynomial derivative;
        private readonly List<ComplexNumber> roots;

        public NewtonFractalGenerator(Polynomial polynomial)
        {
            this.polynomial = polynomial;
            derivative = polynomial.Derive();
            roots = new List<ComplexNumber>();
        }

        /// <summary>
        /// Generates the fractal image of the polynomial over the given area of the complex plane.
        /// </summary>
        /// <param name="width">Width of the image in pixels</param>
        /// <param name="height">Height of the image in pixels</param>
        /// <param name="xMin">Minimum of the real axis</param>
        /// <param name="xMax">Maximum of the real axis</param>
        /// <param name="yMin">Minimum of the imaginary axis</param>
        /// <param name="yMax">Maximum of the imaginary axis</param>
        /// <returns>Bitmap with the rendered fractal</returns>
        public Bitmap Generate(int width, int height, double xMin, double xMax, double yMin, double yMax)
        {
            Bitmap image = new Bitmap(width, height);
            double xStep = (xMax - xMin) / width;
            double yStep = (yMax - yMin) / height;

            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    ComplexNumber point = CreatePoint(xMin + column * xStep, yMin + row * yStep);
                    int iterations = FindRoot(ref point);
                    int rootIndex = GetRootIndex(point);
                    image.SetPixel(column, row, GetRootColor(rootIndex, iterations));
                }
            }
            return image;
        }

        private static ComplexNumber CreatePoint(double x, double y)
        {
            ComplexNumber point = new ComplexNumber
            {
                RealPart = x,
                ImaginaryPart = y
            };

            if (point.RealPart == 0)
            {
                point.RealPart = CoordinateOffset;
            }
            if (point.ImaginaryPart == 0)
            {
                point.ImaginaryPart = CoordinateOffset;
            }
            return point;
        }

        /// <summary>
        /// Finds a root of the polynomial from the given starting point using Newton's iteration.
        /// </summary>
        /// <param name="point">Starting point; holds the found root when the method returns</param>
        /// <returns>Number of performed iterations</returns>
        private int FindRoot(ref ComplexNumber point)
        {
            int iterations = 0;
            for (int i = 0; i < MaxIterations; i++)
            {
                ComplexNumber difference = polynomial.Evaluate(point).Divide(derivative.Evaluate(point));
                point = point.Subtract(difference);

                if (GetSquaredMagnitude(difference) >= ConvergenceThreshold)
                {
                    i--;
                }
                iterations++;
            }
            return iterations;
        }

        /// <summary>
        /// Returns the index of the root the given point converged to,
        /// registering it as a new root when it has not been seen yet.
        /// </summary>
        private int GetRootIndex(ComplexNumber point)
        {
            for (int i = 0; i < roots.Count; i++)
            {
                ComplexNumber distance = point.Subtract(roots[i]);
                if (GetSquaredMagnitude(distance) <= RootTolerance)
                {
                    return i;
                }
            }
            roots.Add(point);
            return roots.Count;
        }

        private static Color GetRootColor(int rootIndex, int iterations)
        {
            Color color = Colors[rootIndex % Colors.Length];
            int darkening = iterations * ColorDarkeningStep;
            return Color.FromArgb(
                ClampToByte(color.R - darkening),
                ClampToByte(color.G - darkening),
                ClampToByte(color.B - darkening));
        }

        private static int ClampToByte(int value)
        {
            return Math.Min(Math.Max(0, value), 255);
        }

        private static double GetSquaredMagnitude(ComplexNumber number)
        {
            return number.RealPart * number.RealPart + number.ImaginaryPart * number.ImaginaryPart;
        }
    }
}
