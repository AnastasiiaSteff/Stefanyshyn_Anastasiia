using System;

namespace cSharp3
{
    public class ComplexNumber : RealNumber
    {
        private double imaginary;

        public double Imaginary
        {
            get { return imaginary; }
            set { imaginary = value; }
        }

        public override double Norm
        {
            get { return Math.Sqrt(this.value * this.value + this.imaginary * this.imaginary); }
        }

        public ComplexNumber() : base(0)
        {
            imaginary = 0;
        }

        public ComplexNumber(double real, double imag) : base(real)
        {
            this.imaginary = imag;
        }

        public ComplexNumber(ComplexNumber other) : base(other)
        {
            if (other != null)
            {
                this.imaginary = other.imaginary;
            }
        }
        public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right)
        {
            return new ComplexNumber(left.Value + right.Value, left.Imaginary + right.Imaginary);
        }

        public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right)
        {
            return new ComplexNumber(left.Value - right.Value, left.Imaginary - right.Imaginary);
        }

        public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right)
        {
            //(a+bi)(c+di)=(ac-bd)+(bc+ad)i
            double r = left.Value * right.Value - left.Imaginary * right.Imaginary;
            double i = left.Value * right.Imaginary + left.Imaginary * right.Value;
            return new ComplexNumber(r, i);
        }

        public static ComplexNumber operator /(ComplexNumber left, ComplexNumber right)
        {
            double denominator = right.Value * right.Value + right.Imaginary * right.Imaginary;
            if (denominator == 0)
                throw new DivideByZeroException("Ділення на нуль комплексного числа!");

            double r = (left.Value * right.Value + left.Imaginary * right.Imaginary) / denominator;
            double i = (left.Imaginary * right.Value - left.Value * right.Imaginary) / denominator;
            return new ComplexNumber(r, i);
        }
        public override string ToString()
        {
            return $"{this.value} + {this.imaginary}i";
        }

        public static ComplexNumber ParseComplex(string input)
        {
            string clean = input.Replace(" ", "").Replace("i", "").Replace(",", ".");
            int signIndex = clean.IndexOfAny(new char[] { '+', '-' }, 1);

            if (signIndex == -1)
                throw new FormatException("Комплексне число повинно мати формат a+bi або a-bi");

            double real = double.Parse(clean.Substring(0, signIndex));
            double imag = double.Parse(clean.Substring(signIndex));

            return new ComplexNumber(real, imag);
        }

        public override object Clone()
        {
            return new ComplexNumber(this);
        }
    }
}