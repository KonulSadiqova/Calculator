using System;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("+");
            comboBox1.Items.Add("-");
            comboBox1.Items.Add("*");
            comboBox1.Items.Add("/");
            comboBox1.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out double num1) || !double.TryParse(textBox2.Text, out double num2))
            {
                MessageBox.Show("Zəhmət olmasa düzgün ədədlər daxil edin!");
                return;
            }

            string command = comboBox1.SelectedItem?.ToString() ?? "";
            double result = 0;

            switch (command)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num1 == 0 || num2 == 0)
                    {
                        MessageBox.Show("Sıfır ilə bölmə əməliyyatı aparmaq olmaz!");
                        return;
                    }
                    result = num1 / num2;
                    break;
                default:
                    MessageBox.Show("Əməliyyat seçin!");
                    return;
            }

            label5.Text = result.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";
            label5.Text = "0";
        }
    }
}