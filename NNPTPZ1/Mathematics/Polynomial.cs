using System.Collections.Generic;
using System.Text;

namespace NNPTPZ1.Mathematics
{
    /// <summary>
    /// Polynomial with complex coefficients.
    /// Coefficient at index i belongs to x^i.
    /// </summary>
    public class Polynomial
    {
        public List<ComplexNumber> Coefficients { get; } = new List<ComplexNumber>();

        public Polynomial(params ComplexNumber[] coefficients)
        {
            Coefficients.AddRange(coefficients);
        }

        public void AddCoefficient(ComplexNumber coefficient)
        {
            Coefficients.Add(coefficient);
        }

        /// <summary>
        /// Creates the first derivative of this polynomial.
        /// </summary>
        public Polynomial Derive()
        {
            Polynomial derivative = new Polynomial();
            for (int power = 1; power < Coefficients.Count; power++)
            {
                derivative.AddCoefficient(Coefficients[power].Multiply(new ComplexNumber(power, 0)));
            }

            return derivative;
        }

        /// <summary>
        /// Evaluates the polynomial at the given point.
        /// </summary>
        public ComplexNumber Evaluate(ComplexNumber x)
        {
            ComplexNumber result = ComplexNumber.Zero;
            ComplexNumber xPower = new ComplexNumber(1, 0);

            foreach (ComplexNumber coefficient in Coefficients)
            {
                result = result.Add(coefficient.Multiply(xPower));
                xPower = xPower.Multiply(x);
            }

            return result;
        }

        public ComplexNumber Evaluate(double x)
        {
            return Evaluate(new ComplexNumber(x, 0));
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            for (int power = 0; power < Coefficients.Count; power++)
            {
                if (power > 0)
                {
                    builder.Append(" + ");
                }

                builder.Append(Coefficients[power]);
                builder.Append('x', power);
            }

            return builder.ToString();
        }
    }
}
