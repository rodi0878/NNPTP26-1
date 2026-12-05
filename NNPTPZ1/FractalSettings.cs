using System;
using System.Globalization;

namespace NNPTPZ1
{
    /// <summary>
    /// Input parameters of the fractal rendering, parsed from command line arguments.
    /// </summary>
    public class FractalSettings
    {
        private const int ExpectedArgumentCount = 7;

        public int Width { get; set; }
        public int Height { get; set; }
        public double XMin { get; set; }
        public double XMax { get; set; }
        public double YMin { get; set; }
        public double YMax { get; set; }
        public string OutputPath { get; set; }

        public static string Usage =>
            "Usage: NNPTPZ1 <width> <height> <xMin> <xMax> <yMin> <yMax> <outputPath>";

        /// <summary>
        /// Parses arguments in the order: width height xMin xMax yMin yMax outputPath.
        /// </summary>
        public static FractalSettings Parse(string[] args)
        {
            if (args == null || args.Length < ExpectedArgumentCount)
            {
                throw new ArgumentException(Usage);
            }

            return new FractalSettings
            {
                Width = int.Parse(args[0], CultureInfo.InvariantCulture),
                Height = int.Parse(args[1], CultureInfo.InvariantCulture),
                XMin = double.Parse(args[2], CultureInfo.InvariantCulture),
                XMax = double.Parse(args[3], CultureInfo.InvariantCulture),
                YMin = double.Parse(args[4], CultureInfo.InvariantCulture),
                YMax = double.Parse(args[5], CultureInfo.InvariantCulture),
                OutputPath = args[6]
            };
        }
    }
}
