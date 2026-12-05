using System;

namespace NNPTPZ1.Mathematics
{
    /// <summary>
    /// Immutable complex number with real and imaginary part.
    /// </summary>
    public class ComplexNumber
    {
        public static readonly ComplexNumber Zero = new ComplexNumber(0, 0);

        public double Real { get; }
        public double Imaginary { get; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            // (a + bi)(c + di) = (ac - bd) + (ad + bc)i
            return new ComplexNumber(
                Real * other.Real - Imaginary * other.Imaginary,
                Real * other.Imaginary + Imaginary * other.Real);
        }

        public ComplexNumber Divide(ComplexNumber other)
        {
            // (a + bi) / (c + di) = ((a + bi)(c - di)) / (c^2 + d^2)
            double denominator = other.GetSquaredMagnitude();
            ComplexNumber numerator = Multiply(other.GetConjugate());

            return new ComplexNumber(numerator.Real / denominator, numerator.Imaginary / denominator);
        }

        public ComplexNumber GetConjugate()
        {
            return new ComplexNumber(Real, -Imaginary);
        }

        public double GetSquaredMagnitude()
        {
            return Real * Real + Imaginary * Imaginary;
        }

        public double GetMagnitude()
        {
            return Math.Sqrt(GetSquaredMagnitude());
        }

        public double GetAngleInRadians()
        {
            return Math.Atan2(Imaginary, Real);
        }

        public double GetSquaredDistanceTo(ComplexNumber other)
        {
            return Subtract(other).GetSquaredMagnitude();
        }

        public override bool Equals(object obj)
        {
            return obj is ComplexNumber other
                && Real == other.Real
                && Imaginary == other.Imaginary;
        }

        public override int GetHashCode()
        {
            return (Real, Imaginary).GetHashCode();
        }

        public override string ToString()
        {
            return $"({Real} + {Imaginary}i)";
        }
    }
}
