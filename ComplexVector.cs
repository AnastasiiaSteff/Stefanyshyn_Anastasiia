using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace cSharp3
{
    public class ComplexVector : RealNumber, IEnumerable<ComplexNumber>
    {
        private List<ComplexNumber> vectorElements;

        public List<ComplexNumber> VectorElements
        {
            get { return vectorElements; }
            set { vectorElements = value; }
        }

        public int Count => vectorElements.Count;

        public ComplexNumber this[int index]
        {
            get { return vectorElements[index]; }
            set { vectorElements[index] = value; }
        }
        public override double Norm
        {
            get
            {
                double sumOfSquares = 0;
                foreach (var item in vectorElements)
                {
                    // кв модуля кч
                    sumOfSquares += (item.Value * item.Value + item.Imaginary * item.Imaginary);
                }
                return Math.Sqrt(sumOfSquares);
            }
        }
        public ComplexVector() : base(0)
        {
            vectorElements = new List<ComplexNumber>();
        }


        public ComplexVector(ComplexNumber[] elements) : base(elements != null && elements.Length > 0 ? elements[0].Value : 0)
        {
            if (elements == null || elements.Length == 0)
                throw new ArgumentException("Масив не може бути порожнім");

            this.vectorElements = new List<ComplexNumber>();
            for (int i = 0; i < elements.Length; i++)
                this.vectorElements.Add(new ComplexNumber(elements[i]));
        }

        public ComplexNumber GetMaxIterator()
        {
            if (vectorElements.Count == 0) return null;

            ComplexNumber maxNumber = null;
            double maxModulus = -1;

            foreach (ComplexNumber num in this)
            {
                if (num.Norm > maxModulus)
                {
                    maxModulus = num.Norm;
                    maxNumber = num;
                }
            }
            return maxNumber;
        }

        public IEnumerator<ComplexNumber> GetEnumerator()
        {
            return new ComplexVectorEnumerator(vectorElements);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", vectorElements) + "]";
        }

        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var item in vectorElements)
                {
                    writer.WriteLine($"{item.Value};{item.Imaginary}");
                }
            }
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return;

            vectorElements.Clear();
            using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(';');
                    if (parts.Length == 2)
                    {
                        double real = double.Parse(parts[0]);
                        double imag = double.Parse(parts[1]);
                        vectorElements.Add(new ComplexNumber(real, imag));
                    }
                }
            }
        }

        public override object Clone()
        {
            ComplexNumber[] temp = new ComplexNumber[this.vectorElements.Count];
            for (int i = 0; i < this.vectorElements.Count; i++)
            {
                temp[i] = (ComplexNumber)this.vectorElements[i].Clone();
            }
            return new ComplexVector(temp);
        }
    }
}