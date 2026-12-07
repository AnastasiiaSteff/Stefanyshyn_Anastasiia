using System;
using System.IO;

namespace cSharp3
{
    public class RealNumber : IComparable, ICloneable
    {
        protected double value;

        public double Value
        {
            get { return value; }
            set { this.value = value; }
        }

        public virtual double Norm
        {
            get { return Math.Abs(value); }
        }

        public RealNumber()
        {
            value = 0;
        }

        public RealNumber(double val)
        {
            value = val;
        }

        public RealNumber(RealNumber other)
        {
            if (other != null)
            {
                this.value = other.value;
            }
        }

        public static RealNumber operator +(RealNumber left, RealNumber right)
        {
            return new RealNumber(left.Value + right.Value);
        }

        public static RealNumber operator -(RealNumber left, RealNumber right)
        {
            return new RealNumber(left.Value - right.Value);
        }

        public static RealNumber operator *(RealNumber left, RealNumber right)
        {
            return new RealNumber(left.Value * right.Value);
        }

        public static RealNumber operator /(RealNumber left, RealNumber right)
        {
            if (right.Value == 0)
                throw new DivideByZeroException("Ділення на нуль дійсного числа!");
            return new RealNumber(left.Value / right.Value);
        }

        public override string ToString()
        {
            return this.value.ToString();
        }

        public static RealNumber Parse(string input)
        {
            if (double.TryParse(input, out double val))
            {
                return new RealNumber(val);
            }
            throw new FormatException("Некоректний формат числа");
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            RealNumber other = obj as RealNumber;
            if (other != null)
                return this.Norm.CompareTo(other.Norm);
            else
                throw new ArgumentException("Об'єкт не є Дійсним числом (RealNumber)");
        }

        public virtual object Clone()
        {
            return new RealNumber(this.value);
        }
    }
}