using System.Collections.Generic;
using System.Text;

namespace NNPTPZ1.Mathematics
{
    /// <summary>
    /// Represents a polynomial with complex coefficients.
    /// </summary>
    public class Polynomial
    {
        /// <summary>
        /// Coefficients of the polynomial, ordered from the constant term upwards.
        /// </summary>
        public List<ComplexNumber> Coefficients { get; }

        public Polynomial()
        {
            Coefficients = new List<ComplexNumber>();
        }

        public void Add(ComplexNumber coefficient)
        {
            Coefficients.Add(coefficient);
        }

        /// <summary>
        /// Derives this polynomial and creates a new one.
        /// </summary>
        /// <returns>Derivative of this polynomial</returns>
        public Polynomial Derive()
        {
            Polynomial derivative = new Polynomial();
            for (int i = 1; i < Coefficients.Count; i++)
            {
                derivative.Add(Coefficients[i].Multiply(new ComplexNumber { RealPart = i }));
            }
            return derivative;
        }

        /// <summary>
        /// Evaluates the polynomial at the given real point.
        /// </summary>
        /// <param name="point">Point of evaluation</param>
        /// <returns>Value of the polynomial at the given point</returns>
        public ComplexNumber Evaluate(double point)
        {
            return Evaluate(new ComplexNumber { RealPart = point });
        }

        /// <summary>
        /// Evaluates the polynomial at the given complex point.
        /// </summary>
        /// <param name="point">Point of evaluation</param>
        /// <returns>Value of the polynomial at the given point</returns>
        public ComplexNumber Evaluate(ComplexNumber point)
        {
            ComplexNumber result = ComplexNumber.Zero;
            for (int i = 0; i < Coefficients.Count; i++)
            {
                ComplexNumber term = Coefficients[i];
                for (int power = 0; power < i; power++)
                {
                    term = term.Multiply(point);
                }
                result = result.Add(term);
            }
            return result;
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < Coefficients.Count; i++)
            {
                builder.Append(Coefficients[i]);
                for (int power = 0; power < i; power++)
                {
                    builder.Append("x");
                }
                if (i + 1 < Coefficients.Count)
                {
                    builder.Append(" + ");
                }
            }
            return builder.ToString();
        }
    }
}
