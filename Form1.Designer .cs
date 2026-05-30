using System.Drawing;
using System.Windows.Forms;

namespace Lab18_Variant12
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl      = new TabControl();
            tabControl.Location = new Point(8, 8);
            tabControl.Size     = new Size(860, 570);
            tabControl.Font     = new Font("Tahoma", 9.5f);

            tab1 = new TabPage("1. Одновимірний масив");
            tab2 = new TabPage("2. Двовимірний масив");
            tabControl.TabPages.AddRange(new TabPage[] { tab1, tab2 });

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 1
            // ════════════════════════════════════════════════════
            var hdr1 = Hdr("Варіант 12 — Одновимірний масив дійсних чисел", 10);

            // Генерація
            var lSize = Lbl("Розмір n:", 16, 52);
            nudSize1 = Nud(2, 30, 90, 50); nudSize1.Value = 10;

            var lRng = Lbl("Діапазон:", 165, 52);
            nudRangeL = NudD(-20, 0, 238, 50); nudRangeL.Value = -10;
            var lRngMid = Lbl("...", 310, 54);
            nudRangeR = NudD(0, 20, 358, 50); nudRangeR.Value = 10;

            btnGen1  = Btn("Генерувати ▶", 468, 44);
            btnGen1.Click += btnGen1_Click;

            // Поле масиву
            var lArr = Lbl("Масив (можна редагувати):", 16, 90);
            txtArray1 = new TextBox
            {
                Location  = new Point(16, 112),
                Size      = new Size(810, 26),
                Font      = new Font("Consolas", 10f)
            };

            btnLoad1 = Btn("Завантажити з поля ▶", 16, 146);
            btnLoad1.Width = 210;
            btnLoad1.Click += btnLoad1_Click;

            // Завдання 1а
            var lSep1 = Sep(16, 192);

            var lTask1a = Lbl("1а. Номер мінімального за модулем елемента:", 16, 206);
            btnTask1a = Btn("Виконати 1а ▶", 16, 226);
            btnTask1a.Click += btnTask1a_Click;

            // Завдання 1б
            var lSep2 = Sep(16, 270);
            var lTask1b = Lbl("1б. Сума модулів елементів після першого від'ємного:", 16, 284);
            btnTask1b = Btn("Виконати 1б ▶", 16, 304);
            btnTask1b.Click += btnTask1b_Click;

            // Стиснення
            var lSep3 = Sep(16, 348);
            var lComp = Lbl("Стиснення: видалити елементи з інтервалу (", 16, 362);
            nudCompLow  = NudD(-20, 20, 332, 360); nudCompLow.Value  = -1;
            var lCompM  = Lbl(";", 432, 364);
            nudCompHigh = NudD(-20, 20, 450, 360); nudCompHigh.Value =  1;
            var lCompR  = Lbl(")", 550, 364);

            btnCompress = Btn("Стиснути ▶", 16, 390);
            btnCompress.Click += btnCompress_Click;

            // Результат
            lblResult1 = ResLbl(16, 434, 814, 100);

            tab1.Controls.AddRange(new Control[]
            {
                hdr1, lSize, nudSize1, lRng, nudRangeL, lRngMid, nudRangeR, btnGen1,
                lArr, txtArray1, btnLoad1,
                lSep1, lTask1a, btnTask1a,
                lSep2, lTask1b, btnTask1b,
                lSep3, lComp, nudCompLow, lCompM, nudCompHigh, lCompR, btnCompress,
                lblResult1
            });

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 2
            // ════════════════════════════════════════════════════
            var hdr2 = Hdr("Варіант 12 — Двовимірний масив", 10);

            var lRows = Lbl("Рядків:", 16, 52);
            nudRows = Nud(2, 8, 76, 50); nudRows.Value = 4;
            var lCols = Lbl("Стовп.:", 148, 52);
            nudCols = Nud(2, 8, 208, 50); nudCols.Value = 5;

            var lRng2 = Lbl("Діапазон:", 282, 52);
            nudRange2L = NudD(-20, 0, 358, 50); nudRange2L.Value = -10;
            var lR2M = Lbl("...", 458, 54);
            nudRange2R = NudD(0, 20, 476, 50); nudRange2R.Value = 10;

            btnGen2 = Btn("Генерувати ▶", 582, 44);
            btnGen2.Click += btnGen2_Click;

            var lMat = Lbl("Матриця (можна редагувати):", 16, 90);
            txtMatrix = new TextBox
            {
                Multiline  = true,
                ScrollBars = ScrollBars.Both,
                Location   = new Point(16, 112),
                Size       = new Size(810, 160),
                Font       = new Font("Consolas", 10f),
                WordWrap   = false
            };

            btnLoad2 = Btn("Завантажити з поля ▶", 16, 282);
            btnLoad2.Width = 210;
            btnLoad2.Click += btnLoad2_Click;

            var lSep4 = Sep(16, 326);
            var lT2a = Lbl("2а. Сума елементів у верхньому правому та нижньому лівому кутах:", 16, 340);
            btnTask2a = Btn("Виконати 2а ▶", 16, 360);
            btnTask2a.Click += btnTask2a_Click;

            var lSep5 = Sep(16, 404);
            var lT2b = Lbl("2б. Середнє геометричне чотирьох кутів матриці:", 16, 418);
            btnTask2b = Btn("Виконати 2б ▶", 16, 438);
            btnTask2b.Click += btnTask2b_Click;

            lblResult2 = ResLbl(16, 482, 814, 50);
            lblResult2.Height = 60;

            tab2.Controls.AddRange(new Control[]
            {
                hdr2, lRows, nudRows, lCols, nudCols,
                lRng2, nudRange2L, lR2M, nudRange2R, btnGen2,
                lMat, txtMatrix, btnLoad2,
                lSep4, lT2a, btnTask2a,
                lSep5, lT2b, btnTask2b,
                lblResult2
            });

            // ФОРМА
            this.Text            = "Лабораторна робота №18 — Варіант 12";
            this.ClientSize      = new Size(876, 588);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Font            = new Font("Tahoma", 9f);
            this.BackColor       = Color.WhiteSmoke;
            this.Controls.Add(tabControl);
        }

        // ── Фабричні методи ─────────────────────────────────────
        private Label Hdr(string t, int y) => new Label
        {
            Text = t, Location = new Point(16, y), Size = new Size(820, 26),
            Font = new Font("Tahoma", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 80, 160)
        };
        private Label Lbl(string t, int x, int y) => new Label
        {
            Text = t, Location = new Point(x, y),
            Size = new Size(t.Length * 7 + 12, 22),
            Font = new Font("Tahoma", 9f),
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };
        private Label Sep(int x, int y) => new Label
        {
            Text = "", Location = new Point(x, y), Size = new Size(814, 2),
            BorderStyle = BorderStyle.Fixed3D
        };
        private Button Btn(string t, int x, int y) => new Button
        {
            Text = t, Location = new Point(x, y), Size = new Size(160, 32),
            Font = new Font("Tahoma", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(30, 80, 160), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        private NumericUpDown Nud(int min, int max, int x, int y) => new NumericUpDown
        {
            Minimum = min, Maximum = max,
            Location = new Point(x, y), Size = new Size(60, 24),
            Font = new Font("Tahoma", 10f)
        };
        private NumericUpDown NudD(int min, int max, int x, int y) => new NumericUpDown
        {
            Minimum = min, Maximum = max, DecimalPlaces = 1,
            Location = new Point(x, y), Size = new Size(95, 24),
            Font = new Font("Tahoma", 10f)
        };
        private Label ResLbl(int x, int y, int w, int h) => new Label
        {
            Text = "", Location = new Point(x, y), Size = new Size(w, h),
            Font = new Font("Consolas", 9.5f), ForeColor = Color.DarkGreen,
            AutoSize = false, BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White, Padding = new Padding(6)
        };

        // ── Поля форми ───────────────────────────────────────────
        private TabControl tabControl;
        private TabPage    tab1, tab2;

        // Вкладка 1
        private NumericUpDown nudSize1, nudRangeL, nudRangeR;
        private NumericUpDown nudCompLow, nudCompHigh;
        private TextBox       txtArray1;
        private Button        btnGen1, btnLoad1, btnTask1a, btnTask1b, btnCompress;
        private Label         lblResult1;

        // Вкладка 2
        private NumericUpDown nudRows, nudCols, nudRange2L, nudRange2R;
        private TextBox       txtMatrix;
        private Button        btnGen2, btnLoad2, btnTask2a, btnTask2b;
        private Label         lblResult2;
    }
}
