using System;
using System.Windows.Forms;

namespace Курсач
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Class1.SizeY = int.Parse(textBox2.Text);
            Class1.SizeX = int.Parse(textBox1.Text);
            Class1.Return = true;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
