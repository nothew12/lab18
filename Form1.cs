using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab18_Variant12
{
    public partial class Form1 : Form
    {
        private double[]   _arr1  = Array.Empty<double>();
        private double[,]  _arr2  = new double[0, 0];

        public Form1() => InitializeComponent();

        
        private void btnGen1_Click(object sender, EventArgs e)
        {
            int n   = (int)nudSize1.Value;
            double lo = (double)nudRangeL.Value;
            double hi = (double)nudRangeR.Value;

            var rnd = new Random();
            _arr1 = new double[n];
            for (int i = 0; i < n; i++)
                _arr1[i] = Math.Round(lo + rnd.NextDouble() * (hi - lo), 2);

            txtArray1.Text = ArrToStr(_arr1);
            lblResult1.Text = "";
        }

        private void btnLoad1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = txtArray1.Text.Split(
                    new char[]{' ',',',';'}, StringSplitOptions.RemoveEmptyEntries);
                _arr1 = Array.ConvertAll(parts, p => double.Parse(p.Replace('.', ',')));
                Show1($"Завантажено {_arr1.Length} елементів.", true);
            }
            catch { Show1("Помилка! Введіть числа через пробіл або кому.", false); }
        }

        private void btnTask1a_Click(object sender, EventArgs e)
        {
            if (_arr1.Length == 0) { Show1("Спочатку згенеруйте або введіть масив!", false); return; }

            int idx = ArrayTasks.IndexOfMinAbs(_arr1);
            Show1(
                $"Завдання 1а — Мінімальний за модулем елемент:\n" +
                $"  Індекс (з 0): {idx}\n" +
                $"  Значення:     {_arr1[idx]:F4}\n" +
                $"  |Значення|:   {Math.Abs(_arr1[idx]):F4}", true);
        }

        private void btnTask1b_Click(object sender, EventArgs e)
        {
            if (_arr1.Length == 0) { Show1("Спочатку згенеруйте або введіть масив!", false); return; }

            double sum = ArrayTasks.SumAbsAfterFirstNegative(_arr1);

            int neg = -1;
            for (int i = 0; i < _arr1.Length; i++)
                if (_arr1[i] < 0) { neg = i; break; }

            string info = neg == -1
                ? "Від'ємних елементів немає — сума = 0"
                : $"Перший від'ємний: індекс {neg}, значення {_arr1[neg]:F4}\n" +
                  $"Сума модулів елементів після нього: {sum:F4}";

            Show1($"Завдання 1б — Сума модулів після першого від'ємного:\n{info}", true);
        }

        private void btnCompress_Click(object sender, EventArgs e)
        {
            if (_arr1.Length == 0) { Show1("Спочатку згенеруйте або введіть масив!", false); return; }

            double lo = (double)nudCompLow.Value;
            double hi = (double)nudCompHigh.Value;

            if (lo >= hi) { Show1("Нижня межа має бути менша за верхню!", false); return; }

            double[] compressed = ArrayTasks.Compress(_arr1, lo, hi);

            var sb = new StringBuilder();
            sb.AppendLine($"Стиснення: видалення елементів з інтервалу ({lo}; {hi})");
            sb.AppendLine($"До:    [{ArrToStr(_arr1)}]");
            sb.AppendLine($"Після: [{ArrToStr(compressed)}]");

            _arr1 = compressed;
            txtArray1.Text = ArrToStr(_arr1);
            Show1(sb.ToString(), true);
        }

        private void Show1(string text, bool ok)
        {
            lblResult1.Text      = text;
            lblResult1.ForeColor = ok ? Color.DarkGreen : Color.Crimson;
        }

        private string ArrToStr(double[] a)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append("  ");
                sb.Append(a[i].ToString("F2"));
            }
            return sb.ToString();
        }


        private void btnGen2_Click(object sender, EventArgs e)
        {
            int rows = (int)nudRows.Value;
            int cols = (int)nudCols.Value;
            double lo = (double)nudRange2L.Value;
            double hi = (double)nudRange2R.Value;

            var rnd = new Random();
            _arr2 = new double[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    _arr2[r, c] = Math.Round(lo + rnd.NextDouble() * (hi - lo), 1);

            DisplayMatrix();
            lblResult2.Text = "";
        }

        private void btnLoad2_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = (int)nudRows.Value;
                int cols = (int)nudCols.Value;
                string[] parts = txtMatrix.Text.Split(
                    new char[]{' ',',',';','\n','\r','\t'},
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != rows * cols)
                {
                    Show2($"Потрібно рівно {rows * cols} чисел (рядків×стовпців).", false);
                    return;
                }

                _arr2 = new double[rows, cols];
                int idx = 0;
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < cols; c++)
                        _arr2[r, c] = double.Parse(parts[idx++].Replace('.', ','));

                Show2($"Завантажено матрицю {rows}×{cols}.", true);
            }
            catch { Show2("Помилка! Перевірте формат введення.", false); }
        }

       
        private void btnTask2a_Click(object sender, EventArgs e)
        {
            if (_arr2.Length == 0) { Show2("Спочатку згенеруйте матрицю!", false); return; }

            double sum = ArrayTasks.SumTwoCorners(_arr2);
            var (tl, tr, bl, br) = ArrayTasks.GetCorners(_arr2);
            int rows = _arr2.GetLength(0), cols = _arr2.GetLength(1);

            Show2(
                $"Завдання 2а — Сума верхнього правого та нижнього лівого кутів:\n\n" +
                $"  Верхній правий [0,{cols-1}]   = {tr:F2}\n" +
                $"  Нижній лівий   [{rows-1},0] = {bl:F2}\n\n" +
                $"  Сума = {sum:F2}", true);
        }

        private void btnTask2b_Click(object sender, EventArgs e)
        {
            if (_arr2.Length == 0) { Show2("Спочатку згенеруйте матрицю!", false); return; }

            int rows = _arr2.GetLength(0), cols = _arr2.GetLength(1);
            if (rows < 2 || cols < 2) { Show2("Матриця має бути не менше 2×2!", false); return; }

            double geo = ArrayTasks.GeoMeanCorners(_arr2);
            var (tl, tr, bl, br) = ArrayTasks.GetCorners(_arr2);

            Show2(
                $"Завдання 2б — Середнє геометричне чотирьох кутів:\n\n" +
                $"  Верхній лівий  [0,0]           = {tl:F2}\n" +
                $"  Верхній правий [0,{cols-1}]         = {tr:F2}\n" +
                $"  Нижній лівий   [{rows-1},0]       = {bl:F2}\n" +
                $"  Нижній правий  [{rows-1},{cols-1}] = {br:F2}\n\n" +
                $"  ∜(|{tl:F2}| × |{tr:F2}| × |{bl:F2}| × |{br:F2}|) = {geo:F4}", true);
        }

        private void DisplayMatrix()
        {
            int rows = _arr2.GetLength(0);
            int cols = _arr2.GetLength(1);
            var sb = new StringBuilder();
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    sb.Append($"{_arr2[r, c],8:F1}");
                }
                sb.AppendLine();
            }
            txtMatrix.Text = sb.ToString();
        }

        private void Show2(string text, bool ok)
        {
            lblResult2.Text      = text;
            lblResult2.ForeColor = ok ? Color.DarkGreen : Color.Crimson;
        }
    }
}
