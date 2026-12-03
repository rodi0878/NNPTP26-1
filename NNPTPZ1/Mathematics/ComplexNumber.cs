using System;

namespace NNPTPZ1.Mathematics
{
    /// <summary>
    /// Immutable complex number in the algebraic form <c>Real + Imaginary * i</c>.
    /// The imaginary part is stored in single precision.
    /// </summary>
    public readonly struct ComplexNumber : IEquatable<ComplexNumber>
    {
        public static readonly ComplexNumber Zero = new ComplexNumber(0, 0);
        public static readonly ComplexNumber One = new ComplexNumber(1, 0);

        public double Real { get; }

        public float Imaginary { get; }

        /// <summary>
        /// Square of the absolute value. Cheaper than <see cref="Magnitude"/> and sufficient for comparing distances.
        /// </summary>
        public double SquaredMagnitude => Math.Pow(Real, 2) + Math.Pow(Imaginary, 2);

        /// <summary>
        /// Absolute value (distance from the origin).
        /// </summary>
        public double Magnitude => Math.Sqrt(SquaredMagnitude);

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = (float)imaginary;
        }

        /// <summary>
        /// Returns <c>atan(Imaginary / Real)</c> in radians, i.e. a value in the range (-pi/2, pi/2).
        /// The quadrant is not distinguished, so opposite numbers have the same angle.
        /// </summary>
        public double GetAngleInRadians() => Math.Atan(Imaginary / Real);

        public ComplexNumber Conjugate() => new ComplexNumber(Real, -Imaginary);

        public ComplexNumber Add(ComplexNumber other) =>
            new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);

        public ComplexNumber Subtract(ComplexNumber other) =>
            new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);

        public ComplexNumber Multiply(ComplexNumber other) =>
            new ComplexNumber(
                Real * other.Real - Imaginary * other.Imaginary,
                Real * other.Imaginary + Imaginary * other.Real);

        /// <summary>
        /// Divides this number by <paramref name="divisor"/> by multiplying both the numerator
        /// and the denominator by the conjugate of the divisor.
        /// Division by zero follows IEEE 754 semantics (the result contains NaN or infinity).
        /// </summary>
        public ComplexNumber Divide(ComplexNumber divisor)
        {
            ComplexNumber numerator = Multiply(divisor.Conjugate());
            double denominator = divisor.Real * divisor.Real + divisor.Imaginary * divisor.Imaginary;

            return new ComplexNumber(numerator.Real / denominator, numerator.Imaginary / denominator);
        }

        public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right) => left.Add(right);

        public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right) => left.Subtract(right);

        public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right) => left.Multiply(right);

        public static ComplexNumber operator /(ComplexNumber left, ComplexNumber right) => left.Divide(right);

        public static bool operator ==(ComplexNumber left, ComplexNumber right) => left.Equals(right);

        public static bool operator !=(ComplexNumber left, ComplexNumber right) => !left.Equals(right);

        public bool Equals(ComplexNumber other) =>
            Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);

        public override bool Equals(object obj) => obj is ComplexNumber other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (Real.GetHashCode() * 397) ^ Imaginary.GetHashCode();
            }
        }

        public override string ToString() => $"({Real} + {Imaginary}i)";
    }
}
