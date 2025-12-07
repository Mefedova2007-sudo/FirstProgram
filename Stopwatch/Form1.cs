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

namespace Stopwatch
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 10;
        }
        private int hours, minutes, seconds, milliseconds;
        private void startBTN_Click(object sender, EventArgs e) => timer1.Start();
        private void stopBTN_Click(object sender, EventArgs e) => timer1.Stop();

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void resetBTN_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            hours = minutes = milliseconds = seconds = 0;
            UpdateLabel();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            milliseconds += 15;
            if (milliseconds >= 1000)
            {
                milliseconds = 0;
                seconds++;
            }
            if (seconds >= 60)
            {
                seconds = 0;
                minutes++;
            }
            if (minutes >= 60)
            {
                minutes = 0;
                hours++;
            }
            UpdateLabel();
        }
        private void UpdateLabel()
        {
            label1.Text = string.Format($"{hours:00}:{minutes:00}:{seconds:00}:{milliseconds:000}");
        }
    }
}
