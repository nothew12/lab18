using System;

namespace Lab18_Variant12
{
    
    public static class ArrayTasks
    {
       
        public static int IndexOfMinAbs(double[] arr)
        {
            if (arr == null || arr.Length == 0) return -1;

            int minIdx = 0;
            for (int i = 1; i < arr.Length; i++)
            {
                if (Math.Abs(arr[i]) < Math.Abs(arr[minIdx]))
                    minIdx = i;
            }
            return minIdx;
        }

       
        public static double SumAbsAfterFirstNegative(double[] arr)
        {
            if (arr == null || arr.Length == 0) return 0;

            int startIdx = -1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 0) { startIdx = i; break; }
            }

            if (startIdx == -1) return 0; 

            double sum = 0;
            for (int i = startIdx + 1; i < arr.Length; i++)
                sum += Math.Abs(arr[i]);

            return sum;
        }

        public static double[] Compress(double[] arr, double low, double high)
        {
            if (arr == null) return Array.Empty<double>();

            double[] result = new double[arr.Length];
            int writeIdx = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                double v = arr[i];
                if (!(v > low && v < high))
                    result[writeIdx++] = v;
            }
            return result;
        }

 

       
        public static double SumTwoCorners(double[,] matrix)
        {
            if (matrix == null) return 0;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows == 0 || cols == 0) return 0;

            double topRight    = matrix[0,       cols - 1];
            double bottomLeft  = matrix[rows - 1, 0      ];
            return topRight + bottomLeft;
        }

        
        public static double GeoMeanCorners(double[,] matrix)
        {
            if (matrix == null) return 0;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows < 2 || cols < 2) return 0;

            double tl = Math.Abs(matrix[0,        0       ]);
            double tr = Math.Abs(matrix[0,        cols - 1]);
            double bl = Math.Abs(matrix[rows - 1, 0       ]);
            double br = Math.Abs(matrix[rows - 1, cols - 1]);

            double product = tl * tr * bl * br;
            return Math.Pow(product, 0.25); 
        }

       
        public static (double TL, double TR, double BL, double BR) GetCorners(double[,] matrix)
        {
            int r = matrix.GetLength(0) - 1;
            int c = matrix.GetLength(1) - 1;
            return (matrix[0, 0], matrix[0, c], matrix[r, 0], matrix[r, c]);
        }
    }
}
