using System;
using System.Drawing;
using System.Windows.Forms;

namespace LabCalculator
{
    public partial class Form1 : Form
    {
        private TCtrl calcController;
        private TextBox display;

        public Form1()
        {
            InitializeComponent();
            calcController = new TCtrl();

            this.Text = "Универсальный калькулятор";
            this.Size = new Size(420, 500); // Увеличили ширину формы для новых кнопок
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            BuildUI();
        }

        private void BuildUI()
        {
            // Меню выбора режима
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem modeMenu = new ToolStripMenuItem("Режим");

            ToolStripMenuItem realMode = new ToolStripMenuItem("Действительные (P-ичные)");
            realMode.Click += (s, e) => { calcController.SetMode(CalcMode.Real); display.Text = "0"; };

            ToolStripMenuItem fracMode = new ToolStripMenuItem("Простые дроби");
            fracMode.Click += (s, e) => { calcController.SetMode(CalcMode.Fraction); display.Text = "0"; };

            ToolStripMenuItem compMode = new ToolStripMenuItem("Комплексные");
            compMode.Click += (s, e) => { calcController.SetMode(CalcMode.Complex); display.Text = "0"; };

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.Click += (s, e) =>
            {
                string helpText = "Универсальный калькулятор v1.0\n\n" +
                                  "Режимы работы:\n" +
                                  "1. Действительные числа - обычные десятичные дроби.\n" +
                                  "2. Простые дроби - вводите через кнопку 'Sep' (например, 1/2).\n" +
                                  "3. Комплексные числа - вводите через кнопку 'Sep' (например, 2+3).\n\n" +
                                  "Сухоруков Константин, Предко Роман, Дмитрий Козлов ИП215";

                MessageBox.Show(helpText, "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Добавляем меню
            menuStrip.Items.Add(helpMenu);
            modeMenu.DropDownItems.Add(realMode);
            modeMenu.DropDownItems.Add(fracMode);
            modeMenu.DropDownItems.Add(compMode);
            menuStrip.Items.Add(modeMenu);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Дисплей
            display = new TextBox
            {
                Location = new Point(10, 40),
                Size = new Size(380, 40), // Увеличили ширину дисплея
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ReadOnly = true,
                Text = "0",
                TextAlign = HorizontalAlignment.Right
            };
            this.Controls.Add(display);

            // Параметры кнопок
            int bw = 70, bh = 60, pad = 5, startX = 10, startY = 100;

            // Цифры 1-9
            for (int i = 1; i <= 9; i++)
            {
                int digit = i;
                int row = 2 - ((i - 1) / 3);
                int col = (i - 1) % 3;

                Button btn = new Button { Text = i.ToString(), Size = new Size(bw, bh), Font = new Font("Segoe UI", 14), Location = new Point(startX + col * (bw + pad), startY + row * (bh + pad)) };
                btn.Click += (s, e) => display.Text = calcController.ExecEditorCommand(digit);
                this.Controls.Add(btn);
            }

            // Ноль
            Button btn0 = new Button { Text = "0", Size = new Size(bw, bh), Font = new Font("Segoe UI", 14), Location = new Point(startX + bw + pad, startY + 3 * (bh + pad)) };
            btn0.Click += (s, e) => display.Text = calcController.ExecEditorCommand(0);
            this.Controls.Add(btn0);

            // Разделитель
            Button btnSep = new Button { Text = "Sep", Size = new Size(bw, bh), Font = new Font("Segoe UI", 12), Location = new Point(startX + 2 * (bw + pad), startY + 3 * (bh + pad)) };
            btnSep.Click += (s, e) => { display.Text = calcController.Editor.AddSeparator(); };
            this.Controls.Add(btnSep);

            // Знак +/-
            Button btnSign = new Button { Text = "+/-", Size = new Size(bw, bh), Font = new Font("Segoe UI", 12), Location = new Point(startX, startY + 3 * (bh + pad)) };
            btnSign.Click += (s, e) => { display.Text = calcController.Editor.AddSign(); };
            this.Controls.Add(btnSign);

            // Операции
            var ops = new[] { ("+", TOprtn.Add), ("-", TOprtn.Sub), ("*", TOprtn.Mul), ("/", TOprtn.Div) };
            for (int i = 0; i < ops.Length; i++)
            {
                var op = ops[i];
                Button btnOp = new Button { Text = op.Item1, Size = new Size(bw, bh), Font = new Font("Segoe UI", 14), Location = new Point(startX + 3 * (bw + pad), startY + i * (bh + pad)) };
                btnOp.Click += (s, e) => display.Text = calcController.ExecOperation(op.Item2);
                this.Controls.Add(btnOp);
            }

            // НОВЫЕ КНОПКИ: Функции "Квадрат" и "1/x"
            Button btnSqr = new Button { Text = "Sqr", Size = new Size(bw, bh), Font = new Font("Segoe UI", 14), Location = new Point(startX + 4 * (bw + pad), startY + 0 * (bh + pad)) };
            btnSqr.Click += (s, e) => display.Text = calcController.ExecFunc(TFunc.Sqr);
            this.Controls.Add(btnSqr);

            Button btnRev = new Button { Text = "1/x", Size = new Size(bw, bh), Font = new Font("Segoe UI", 14), Location = new Point(startX + 4 * (bw + pad), startY + 1 * (bh + pad)) };
            btnRev.Click += (s, e) => display.Text = calcController.ExecFunc(TFunc.Rev);
            this.Controls.Add(btnRev);

            // Кнопки управления (Сброс и Равно)
            Button btnC = new Button { Text = "C", Size = new Size(bw, bh), Font = new Font("Segoe UI", 14), ForeColor = Color.Red, Location = new Point(startX, startY + 4 * (bh + pad)) };
            btnC.Click += (s, e) => { calcController.Reset(); display.Text = "0"; };
            this.Controls.Add(btnC);

            Button btnEq = new Button { Text = "=", Size = new Size(bw * 3 + pad * 2, bh), Font = new Font("Segoe UI", 14), Location = new Point(startX + bw + pad, startY + 4 * (bh + pad)) };
            btnEq.Click += (s, e) => display.Text = calcController.Calculate();
            this.Controls.Add(btnEq);
        }
    }
}