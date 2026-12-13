using System;

namespace NNPTPZ1.Mathematics
{
    /// <summary>
    /// Represents a complex number and provides basic arithmetic operations.
    /// </summary>
    public class ComplexNumber
    {
        public double RealPart { get; set; }
        public double ImaginaryPart { get; set; }

        public static readonly ComplexNumber Zero = new ComplexNumber
        {
            RealPart = 0,
            ImaginaryPart = 0
        };

        public ComplexNumber Add(ComplexNumber addend)
        {
            return new ComplexNumber
            {
                RealPart = RealPart + addend.RealPart,
                ImaginaryPart = ImaginaryPart + addend.ImaginaryPart
            };
        }

        public ComplexNumber Subtract(ComplexNumber subtrahend)
        {
            return new ComplexNumber
            {
                RealPart = RealPart - subtrahend.RealPart,
                ImaginaryPart = ImaginaryPart - subtrahend.ImaginaryPart
            };
        }

        public ComplexNumber Multiply(ComplexNumber multiplier)
        {
            return new ComplexNumber
            {
                RealPart = RealPart * multiplier.RealPart - ImaginaryPart * multiplier.ImaginaryPart,
                ImaginaryPart = RealPart * multiplier.ImaginaryPart + ImaginaryPart * multiplier.RealPart
            };
        }

        public ComplexNumber Divide(ComplexNumber divisor)
        {
            ComplexNumber numerator = Multiply(new ComplexNumber
            {
                RealPart = divisor.RealPart,
                ImaginaryPart = -divisor.ImaginaryPart
            });
            double denominator = divisor.RealPart * divisor.RealPart + divisor.ImaginaryPart * divisor.ImaginaryPart;

            return new ComplexNumber
            {
                RealPart = numerator.RealPart / denominator,
                ImaginaryPart = numerator.ImaginaryPart / denominator
            };
        }

        public double GetAbsoluteValue()
        {
            return Math.Sqrt(RealPart * RealPart + ImaginaryPart * ImaginaryPart);
        }

        public double GetAngle()
        {
            return Math.Atan(ImaginaryPart / RealPart);
        }

        public override bool Equals(object obj)
        {
            if (obj is ComplexNumber other)
            {
                return other.RealPart == RealPart && other.ImaginaryPart == ImaginaryPart;
            }
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return RealPart.GetHashCode() ^ ImaginaryPart.GetHashCode();
        }

        public override string ToString()
        {
            return $"({RealPart} + {ImaginaryPart}i)";
        }
    }
}
