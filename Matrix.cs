using System;

namespace cSharp3
{
    public class Matrix : RealNumber
    {
        private double[,] matrix;
        private int rows, cols;

        public double[,] Matrixx
        {
            get { return matrix; }
            set
            {
                matrix = value;
                rows = value.GetLength(0);
                cols = value.GetLength(1);
            }
        }

        public int Rows => rows;
        public int Cols => cols;

        public override double Norm
        {
            get
            {
                double max = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        double absVal = Math.Abs(matrix[i, j]);
                        if (absVal > max) max = absVal;
                    }
                }
                return max;
            }
        }

        public Matrix(double[,] mat) : base(mat.Length > 0 ? mat[0, 0] : 0)
        {
            this.rows = mat.GetLength(0);
            this.cols = mat.GetLength(1);
            this.matrix = (double[,])mat.Clone();
        }

        public Matrix(Matrix other) : base(other)
        {
            if (other != null)
            {
                this.rows = other.rows;
                this.cols = other.cols;
                this.matrix = (double[,])other.matrix.Clone();
            }
        }
        public static Matrix operator /(Matrix left, Matrix right)
        {
            if (left.Rows != right.Rows || left.Cols != right.Cols)
            {
                throw new ArgumentException("Матриці повинні мати однакові розміри для поелементного ділення!");
            }
            int r = left.Rows;
            int c = left.Cols;
            double[,] resultTable = new double[r, c];

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (right.Matrixx[i, j] == 0)
                    {
                        throw new DivideByZeroException($"Ділення на нуль у матриці в позиції [{i}, {j}]!");
                    }
                    resultTable[i, j] = left.Matrixx[i, j] / right.Matrixx[i, j];
                }
            }
            return new Matrix(resultTable);
        }
        public override string ToString()
        {
            string res = "";
            for (int i = 0; i < rows; i++)
            {
                res += "{ ";
                for (int j = 0; j < cols; j++) res += matrix[i, j] + " ";
                res += "} ";
            }
            return res.Trim();
        }

        public static Matrix ParseMatrix(string input)
        {
            var lines = input.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            int r = lines.Length;
            int c = lines[0].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
            double[,] mat = new double[r, c];

            for (int i = 0; i < r; i++)
            {
                var nums = lines[i].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < c; j++)
                {
                    mat[i, j] = double.Parse(nums[j]);
                }
            }
            return new Matrix(mat);
        }

        public override object Clone()
        {
            return new Matrix(this);
        }
    }
}