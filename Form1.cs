using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;


namespace bil203FinalOdevi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            sorgu1 sorgu1 = new sorgu1();
            sorgu1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            sorgu2 sorgu2 = new sorgu2();   
            sorgu2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sorgu3 sorgu3 = new sorgu3();
            sorgu3.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sorgu4 sorgu4 = new sorgu4();
            sorgu4.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sorgu5 sorgu5 = new sorgu5();
            sorgu5.Show();
        }
    }
}
