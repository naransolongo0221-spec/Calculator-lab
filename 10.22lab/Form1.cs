using System;
using System.Data;
using System.Windows.Forms;

namespace _10._22lab
{
    public partial class Form1 : Form
    {
        double memory = 0;
        bool isResult = false;

        public Form1()
        {
            InitializeComponent();
            textBox1.KeyDown += textBox1_KeyDown;
        }

        // ENTER дарахад бодох
        private void textBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CalculateResult();
                e.SuppressKeyPress = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            isResult = false;
        }

        // Тоо оруулах
        private void AddNumber(string number)
        {
            if (isResult)
            {
                textBox1.Text = number;
                isResult = false;
                return;
            }

            if (textBox1.Text == "0" ||
                textBox1.Text == "Error" ||
                textBox1.Text == "0-d huvaaj bolohgui")
            {
                textBox1.Text = number;
            }
            else
            {
                textBox1.Text += number;
            }
        }

        // Үйлдэл оруулах
        private void AddOperator(string op)
        {
            if (textBox1.Text == "Error" ||
                textBox1.Text == "0-d huvaaj bolohgui")
                return;

            if (isResult)
                isResult = false;

            textBox1.Text += op;
        }

        // Тооцоолол хийх нийтлэг функц
        private void CalculateResult()
        {
            try
            {
                var result = new DataTable().Compute(textBox1.Text, null);
                double num = Convert.ToDouble(result);

                if (double.IsInfinity(num) || double.IsNaN(num))
                {
                    textBox1.Text = "0-d huvaaj bolohgui";
                }
                else
                {
                    textBox1.Text = num.ToString();
                }

                isResult = true;
                textBox1.SelectionStart = textBox1.Text.Length;
            }
            catch
            {
                textBox1.Text = "Error";
                isResult = true;
            }
        }

        // M+
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                memory += double.Parse(textBox1.Text);
            }
            catch
            {
                textBox1.Text = "Error";
                isResult = true;
            }
        }

        // MR
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = memory.ToString();
            isResult = true;
        }

        // MC
        private void button5_Click(object sender, EventArgs e)
        {
            memory = 0;
        }

        // 7
        private void button6_Click(object sender, EventArgs e)
        {
            AddNumber("7");
        }

        // 8
        private void button7_Click(object sender, EventArgs e)
        {
            AddNumber("8");
        }

        // 9
        private void button8_Click(object sender, EventArgs e)
        {
            AddNumber("9");
        }

        // 4
        private void button10_Click(object sender, EventArgs e)
        {
            AddNumber("4");
        }

        // /
        private void button11_Click(object sender, EventArgs e)
        {
            AddOperator("/");
        }

        // √
        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);

                if (val < 0)
                    textBox1.Text = "Error";
                else
                    textBox1.Text = Math.Sqrt(val).ToString();

                isResult = true;
            }
            catch
            {
                textBox1.Text = "Error";
                isResult = true;
            }
        }

        // %
        private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                textBox1.Text = (double.Parse(textBox1.Text) / 100).ToString();
                isResult = true;
            }
            catch
            {
                textBox1.Text = "Error";
                isResult = true;
            }
        }

        // 1
        private void button15_Click(object sender, EventArgs e)
        {
            AddNumber("1");
        }

        // 6
        private void button16_Click(object sender, EventArgs e)
        {
            AddNumber("6");
        }

        // 5
        private void button17_Click(object sender, EventArgs e)
        {
            AddNumber("5");
        }

        // *
        private void button18_Click(object sender, EventArgs e)
        {
            AddOperator("*");
        }

        // 2
        private void button19_Click(object sender, EventArgs e)
        {
            AddNumber("2");
        }

        // 3
        private void button20_Click(object sender, EventArgs e)
        {
            AddNumber("3");
        }

        // -
        private void button21_Click(object sender, EventArgs e)
        {
            AddOperator("-");
        }

        // Бутархайн цэг
        private void button23_Click(object sender, EventArgs e)
        {
            if (isResult)
            {
                textBox1.Text = "0.";
                isResult = false;
            }
            else if (!textBox1.Text.EndsWith("."))
            {
                textBox1.Text += ".";
            }
        }

        // 0
        private void button24_Click(object sender, EventArgs e)
        {
            AddNumber("0");
        }

        // +
        private void button27_Click(object sender, EventArgs e)
        {
            AddOperator("+");
        }

        // =
        private void button28_Click(object sender, EventArgs e)
        {
            CalculateResult();
        }

        // C
        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            isResult = false;
        }

        // Backspace
        private void button4_Click_1(object sender, EventArgs e)
        {
            if (isResult || textBox1.Text.Length <= 1)
            {
                textBox1.Text = "0";
            }
            else
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }

            isResult = false;
        }

        // Тэмдэг солих +/-
        private void buttonSign_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                textBox1.Text = (-val).ToString();
                isResult = true;
            }
            catch
            {
                textBox1.Text = "Error";
                isResult = true;
            }
        }

        private void editToolStripMenuItem1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}