using System;
using System.Collections.Generic;
using System.Linq;

namespace NNPTPZ1.Mathematics
{
    /// <summary>
    /// Polynomial with complex coefficients.
    /// Coefficients are ordered from the lowest degree, i.e. <c>[a0, a1, a2]</c> means <c>a0 + a1*x + a2*x^2</c>.
    /// </summary>
    public class Polynomial
    {
        private readonly List<ComplexNumber> coefficients;

        public IReadOnlyList<ComplexNumber> Coefficients => coefficients.AsReadOnly();

        public Polynomial(params ComplexNumber[] coefficients)
            : this((IEnumerable<ComplexNumber>)coefficients)
        {
        }

        public Polynomial(IEnumerable<ComplexNumber> coefficients)
        {
            if (coefficients == null)
            {
                throw new ArgumentNullException(nameof(coefficients));
            }

            this.coefficients = coefficients.ToList();
        }

        /// <summary>
        /// Appends a coefficient of the next higher degree.
        /// </summary>
        public void Add(ComplexNumber coefficient) => coefficients.Add(coefficient);

        /// <summary>
        /// Creates the first derivative of this polynomial.
        /// </summary>
        public Polynomial Derive()
        {
            IEnumerable<ComplexNumber> derivedCoefficients = coefficients
                .Skip(1)
                .Select((coefficient, index) => coefficient.Multiply(new ComplexNumber(index + 1, 0)));

            return new Polynomial(derivedCoefficients);
        }

        /// <summary>
        /// Evaluates the polynomial at the given real point.
        /// </summary>
        public ComplexNumber Evaluate(double x) => Evaluate(new ComplexNumber(x, 0));

        /// <summary>
        /// Evaluates the polynomial at the given point.
        /// </summary>
        public ComplexNumber Evaluate(ComplexNumber x)
        {
            ComplexNumber result = ComplexNumber.Zero;
            ComplexNumber power = ComplexNumber.One;

            foreach (ComplexNumber coefficient in coefficients)
            {
                result = result.Add(coefficient.Multiply(power));
                power = power.Multiply(x);
            }

            return result;
        }

        /// <summary>
        /// Returns e.g. <c>(1 + 0i) + (0 + 0i)x + (1 + 0i)xx</c> for <c>1 + x^2</c>.
        /// </summary>
        public override string ToString()
        {
            IEnumerable<string> terms = coefficients
                .Select((coefficient, degree) => coefficient + new string('x', degree));

            return string.Join(" + ", terms);
        }
    }
}
