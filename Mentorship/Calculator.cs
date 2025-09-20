namespace Mentorship
{
    public class Calculator
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Denominator cannot be zero.");

            return a / b;
        }
    }
}
