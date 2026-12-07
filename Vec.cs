using System;
using System.Linq;

namespace cSharp3
{
    public class Vec : RealNumber
    {
        private double[] elements;

        public double[] Elements
        {
            get { return elements; }
            set { elements = value; }
        }

        public override double Norm
        {
            get
            {
                double sum = this.elements.Sum(x => x * x);
                return Math.Sqrt(sum);
            }
        }

        public Vec(double[] array) : base(array.Length > 0 ? array[0] : 0)
        {
            this.elements = (double[])array.Clone();
        }

        public Vec(Vec other) : base(other)
        {
            if (other != null)
            {
                this.elements = (double[])other.elements.Clone();
            }
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", this.elements) + "]";
        }

        public static Vec ParseVector(string input)
        {
            string[] words = input.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            double[] arr = new double[words.Length];

            for (int i = 0; i < words.Length; i++)
            {
                arr[i] = double.Parse(words[i]);
            }
            return new Vec(arr);
        }

        public override object Clone()
        {
            return new Vec(this);
        }
    }
}