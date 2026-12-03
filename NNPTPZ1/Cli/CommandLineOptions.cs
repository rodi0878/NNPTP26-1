using System.Globalization;
using NNPTPZ1.Fractal;

namespace NNPTPZ1.Cli
{
    /// <summary>
    /// Parsed command line arguments of the application.
    /// </summary>
    public class CommandLineOptions
    {
        public const string Usage =
            "Usage: NNPTPZ1 <width> <height> <minReal> <maxReal> <minImaginary> <maxImaginary> <outputFile>";

        private const int RequiredArgumentCount = 7;

        public int Width { get; }

        public int Height { get; }

        public ComplexPlaneArea Area { get; }

        public string OutputPath { get; }

        public CommandLineOptions(int width, int height, ComplexPlaneArea area, string outputPath)
        {
            Width = width;
            Height = height;
            Area = area;
            OutputPath = outputPath;
        }

        /// <summary>
        /// Parses the arguments. Numbers are expected in the format of the current culture.
        /// </summary>
        /// <exception cref="CommandLineException">The arguments are missing or invalid.</exception>
        public static CommandLineOptions Parse(string[] args)
        {
            if (args == null || args.Length < RequiredArgumentCount)
            {
                throw new CommandLineException($"Expected {RequiredArgumentCount} arguments.");
            }

            int width = ParsePositiveInt(args[0], "width");
            int height = ParsePositiveInt(args[1], "height");
            if (width != height)
            {
                throw new CommandLineException("Only square images are supported, width must be equal to height.");
            }

            var area = new ComplexPlaneArea(
                ParseDouble(args[2], "minReal"),
                ParseDouble(args[3], "maxReal"),
                ParseDouble(args[4], "minImaginary"),
                ParseDouble(args[5], "maxImaginary"));
            string outputPath = args[6];

            return new CommandLineOptions(width, height, area, outputPath);
        }

        private static int ParsePositiveInt(string value, string name)
        {
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out int result) || result <= 0)
            {
                throw new CommandLineException($"Argument '{name}' must be a positive integer, but was '{value}'.");
            }

            return result;
        }

        private static double ParseDouble(string value, string name)
        {
            const NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands;
            if (!double.TryParse(value, style, CultureInfo.CurrentCulture, out double result))
            {
                throw new CommandLineException($"Argument '{name}' must be a number, but was '{value}'.");
            }

            return result;
        }
    }
}
