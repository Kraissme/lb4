using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateResult()
        {
            // Очищаем поля перед каждым пересчётом
            textBox2.Clear();
            textBox3.Clear();

            // Проверяем, выбрана ли функция и введено ли число
            if (listBox1.SelectedItem == null || string.IsNullOrWhiteSpace(textBox1.Text))
                return;

            if (!double.TryParse(textBox1.Text, out double x))
            {
                textBox3.Text = "Введите число";
                return;
            }

            string func = listBox1.SelectedItem.ToString();
            textBox2.Text = func; // Во 2-й TextBox выводим имя выбранной функции

            double result = 0;
            try
            {
                switch (func)
                {
                    case "sin":
                        result = Math.Sin(x);
                        break;
                    case "cos":
                        result = Math.Cos(x);
                        break;
                    case "tg":
                        result = Math.Tan(x);
                        break;
                    default:
                        return;
                }

                // В 3-й TextBox выводим вычисленное значение (4 знака после запятой)
                textBox3.Text = result.ToString("F4");
            }
            catch
            {
                textBox3.Text = "Не определено";
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}