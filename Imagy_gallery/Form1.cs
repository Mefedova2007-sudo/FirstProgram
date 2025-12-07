using System;
using System.Windows.Forms;

namespace Imagy_gallery
{
    public partial class Form1 : Form
    {
        int currentIndex = 0;
        private readonly object[] images =
        {
            Properties.Resources.The_Finals_1,
            Properties.Resources.The_Finals_2,
            Properties.Resources.The_Finals_3,
            Properties.Resources.The_Finals_4,
            Properties.Resources.The_Finals_6
        };
        public Form1()
        {
            InitializeComponent();
            ShowImage();
        }
        private void Next_Click(object sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex >= images.Length) currentIndex = 0;
            ShowImage();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = images.Length - 1;
            ShowImage();
        }
        private void ShowImage()
        {
            pictureBox1.Image = (System.Drawing.Image)images[currentIndex];
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
