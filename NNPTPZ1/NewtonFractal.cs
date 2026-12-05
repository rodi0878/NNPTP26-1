using System;
using System.Collections.Generic;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    /// <summary>
    /// Renders a Newton fractal of the given polynomial.
    /// See more at: https://en.wikipedia.org/wiki/Newton_fractal
    /// </summary>
    public class NewtonFractal
    {
        private const int ConvergedIterationCount = 30;
        private const double ConvergenceThreshold = 0.5;
        private const double RootTolerance = 0.01;
        private const double ZeroReplacement = 0.0001;
        private const int DarkeningPerIteration = 2;

        private static readonly Color[] RootColors =
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange,
            Color.Fuchsia, Color.Gold, Color.Cyan, Color.Magenta
        };

        private readonly Polynomial polynomial;
        private readonly Polynomial derivative;
        private readonly List<ComplexNumber> roots = new List<ComplexNumber>();

        public IReadOnlyList<ComplexNumber> FoundRoots => roots;

        public NewtonFractal(Polynomial polynomial)
        {
            this.polynomial = polynomial;
            derivative = polynomial.Derive();
        }

        public Bitmap Render(FractalSettings settings)
        {
            Bitmap bitmap = new Bitmap(settings.Width, settings.Height);
            double xStep = (settings.XMax - settings.XMin) / settings.Width;
            double yStep = (settings.YMax - settings.YMin) / settings.Height;

            for (int row = 0; row < settings.Height; row++)
            {
                for (int column = 0; column < settings.Width; column++)
                {
                    ComplexNumber point = new ComplexNumber(
                        settings.XMin + column * xStep,
                        settings.YMin + row * yStep);

                    bitmap.SetPixel(column, row, GetPixelColor(point));
                }
            }

            return bitmap;
        }

        private Color GetPixelColor(ComplexNumber point)
        {
            int iterations = FindRoot(AvoidZeroComponents(point), out ComplexNumber root);
            int rootIndex = GetRootIndex(root);

            return CreateColor(rootIndex, iterations);
        }

        /// <summary>
        /// Finds a root of the polynomial using Newton's iteration.
        /// </summary>
        /// <returns>Number of iterations it took.</returns>
        public int FindRoot(ComplexNumber startingPoint, out ComplexNumber root)
        {
            ComplexNumber current = startingPoint;
            int iterations = 0;
            int convergedIterations = 0;

            while (convergedIterations < ConvergedIterationCount)
            {
                ComplexNumber step = polynomial.Evaluate(current).Divide(derivative.Evaluate(current));
                current = current.Subtract(step);
                iterations++;

                if (step.GetSquaredMagnitude() < ConvergenceThreshold)
                {
                    convergedIterations++;
                }
            }

            root = current;
            return iterations;
        }

        /// <summary>
        /// Returns index of an already found root close to the given one,
        /// or remembers the given root as a new one.
        /// </summary>
        public int GetRootIndex(ComplexNumber root)
        {
            for (int i = 0; i < roots.Count; i++)
            {
                if (roots[i].GetSquaredDistanceTo(root) <= RootTolerance)
                {
                    return i;
                }
            }

            roots.Add(root);
            return roots.Count - 1;
        }

        private static ComplexNumber AvoidZeroComponents(ComplexNumber point)
        {
            return new ComplexNumber(
                point.Real == 0 ? ZeroReplacement : point.Real,
                point.Imaginary == 0 ? ZeroReplacement : point.Imaginary);
        }

        private static Color CreateColor(int rootIndex, int iterations)
        {
            Color baseColor = RootColors[rootIndex % RootColors.Length];
            int darkening = iterations * DarkeningPerIteration;

            return Color.FromArgb(
                ClampColorComponent(baseColor.R - darkening),
                ClampColorComponent(baseColor.G - darkening),
                ClampColorComponent(baseColor.B - darkening));
        }

        private static int ClampColorComponent(int value)
        {
            return Math.Min(Math.Max(0, value), 255);
        }
    }
}
