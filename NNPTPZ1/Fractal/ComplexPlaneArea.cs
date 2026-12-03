using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Rectangular area of the complex plane that is mapped onto the image.
    /// A minimum greater than the maximum flips the image along that axis.
    /// </summary>
    public class ComplexPlaneArea
    {
        public double MinReal { get; }

        public double MaxReal { get; }

        public double MinImaginary { get; }

        public double MaxImaginary { get; }

        public ComplexPlaneArea(double minReal, double maxReal, double minImaginary, double maxImaginary)
        {
            MinReal = minReal;
            MaxReal = maxReal;
            MinImaginary = minImaginary;
            MaxImaginary = maxImaginary;
        }

        /// <summary>
        /// Converts pixel coordinates of an image with the given size to the point of the complex plane.
        /// The column is mapped to the real axis, the row to the imaginary axis.
        /// </summary>
        public ComplexNumber PixelToPoint(int column, int row, int imageWidth, int imageHeight)
        {
            double realStep = (MaxReal - MinReal) / imageWidth;
            double imaginaryStep = (MaxImaginary - MinImaginary) / imageHeight;

            return new ComplexNumber(MinReal + column * realStep, MinImaginary + row * imaginaryStep);
        }
    }
}
