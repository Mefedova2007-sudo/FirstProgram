using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HomeWork_
{
    public partial class Form1 : Form
    {
        private int a = 0;
        private int b = 0;
        string[] list = { "слово", "зачёт", "автомат", "балы", "The Finals" };
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        Random random = new Random();
        private void button1_Click(object sender, EventArgs e) => label3.Text = list[random.Next(list.Length)];
        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == label3.Text)
            {
                a++;
                label1.Text = $"Правильных слов {a}";
            }
            else
            {
                b++;
                label2.Text = $"Не правильных слов {b}";
            }
            label3.Text = list[random.Next(list.Length)];
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
