using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial_1_Bim_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            { MessageBox.Show("Ingrese un numero en el primer campo"); }

            if (textBox2.Text == "")
            { MessageBox.Show("Ingrese un numero en el segundo campo"); }

            //Checar lo ingrtesado es uun numero
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el segundo campo");
                return;
            }
            double resultado = num1 + num2;
            label3.Text = resultado.ToString() ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            { MessageBox.Show("Ingrese un numero en el primer campo"); }
            if (textBox2.Text == "")
            { MessageBox.Show("Ingrese un numero en el segundo campo"); }
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el segundo campo");
                return;
            }
            double resultado = num1 - num2;
            label4.Text = resultado.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            { MessageBox.Show("Ingrese un numero en el primer campo"); }
            if (textBox2.Text == "")
            { MessageBox.Show("Ingrese un numero en el segundo campo"); }
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el segundo campo");
                return;
            }
            double resultado = num1 * num2;
            label5.Text = resultado.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            { MessageBox.Show("Ingrese un numero en el primer campo"); }
            if (textBox2.Text == "")
            { MessageBox.Show("Ingrese un numero en el segundo campo"); }
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el segundo campo");
                return;
            }
            if (num2 == 0)
            {
                MessageBox.Show("ERROR, No se puede dividir entre cero");
                return;
            }
            double resultado = num1 / num2;
            label6.Text = resultado.ToString();
            }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            { MessageBox.Show("Ingrese un numero en el primer campo"); }
            if (textBox2.Text == "")
            { MessageBox.Show("Ingrese un numero en el segundo campo"); }
            if (!double.TryParse(textBox1.Text, out double num1))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out double num2))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el segundo campo");
                return;
            }
            double resultado = Math.Sqrt(num1);
            label8.Text = resultado.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            { MessageBox.Show("Ingrese un numero en el primer campo"); }
            if (textBox2.Text == "")
            { MessageBox.Show("Ingrese un numero en el segundo campo"); }
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el primer campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, Ingrerse un numero valido en el segundo campo");
                return;
            }
            double resultado = Math.Pow(num1, num2);
            label7.Text = resultado.ToString();
        }
    }
}
