using System;
using System.Data;
using System.Windows.Forms;

namespace _10._22lab
{
    public partial class Form1 : Form
    {
        double memory = 0; // Санах ойн хувьсагч

        public Form1()
        {
            InitializeComponent();
        }

        // Санах ой: M+ (Одоогийн тоог санах ойд нэмэх)
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                memory += double.Parse(textBox1.Text);
            }
            catch
            {
                textBox1.Text = "Error";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "7";
            else
                textBox1.Text += "7";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "6";
            else
                textBox1.Text += "6";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        private void editToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "5";
            else
                textBox1.Text += "5";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text += "/";
        }

        // Санах ой: MR (Санах ойгоос дуудах)
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = memory.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "8";
            else
                textBox1.Text += "8";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "9";
            else
                textBox1.Text += "9";
        }

        // Санах ой: MC (Санах ой цэвэрлэх)
        private void button5_Click(object sender, EventArgs e)
        {
            memory = 0;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            textBox1.Text += "-";
        }

        // Бутархайн цэг (.)
        private void button23_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.EndsWith("."))
            {
                textBox1.Text += ".";
            }
        }

        // Тэнцүү (=) - Алдаа болон 0-д хуваах шалгалттай
        private void button28_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text.Contains("/0"))
                {
                    textBox1.Text = "0-d huvaaj bolohgui";
                    return;
                }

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
            }
            catch
            {
                textBox1.Text = "Error";
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "3";
            else
                textBox1.Text += "3";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "1";
            else
                textBox1.Text += "1";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "2";
            else
                textBox1.Text += "2";
        }

        // 0 товч (Өмнө нь 3 байсныг 0 болгож зассан)
        private void button24_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "0")
                textBox1.Text += "0";
        }

        private void button27_Click(object sender, EventArgs e)
        {
            textBox1.Text += "+";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || textBox1.Text == "Error" || textBox1.Text == "0-d huvaaj bolohgui")
                textBox1.Text = "4";
            else
                textBox1.Text += "4";
        }

        // Язгуур (√) - Сөрөг тооны алдаа шалгалттай
        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                if (val < 0)
                    textBox1.Text = "Error";
                else
                    textBox1.Text = Math.Sqrt(val).ToString();
            }
            catch
            {
                textBox1.Text = "Error";
            }
        }

        // C (Бүгдийг цэвэрлэх)
        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        // ⌫ (Нэг тэмдэгт устгах / Backspace)
        private void button4_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 1)
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            else
                textBox1.Text = "0";
        }

        // Хувь (%)
        private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                textBox1.Text = (double.Parse(textBox1.Text) / 100).ToString();
            }
            catch
            {
                textBox1.Text = "Error";
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            textBox1.Text += "*";
        }

        // Тэмдэг солих (±) - Энэ методыг ± товчныхоо Click дээр холбоорой
        private void buttonSign_Click(object sender, EventArgs e)
        {
            try
            {
                double val = double.Parse(textBox1.Text);
                textBox1.Text = (-val).ToString();
            }
            catch
            {
                textBox1.Text = "Error";
            }
        }
    }
}