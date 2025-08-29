using System;
using System.Windows.Forms;

namespace Курсач
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Class1.Lcontrol = this;
            Class1.CreateButtons(Class1.Lcontrol);
            Class1.CreateLabels(Class1.Lcontrol);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.ShowDialog();
            Class1.RemoveButtons(Class1.Lcontrol);
            Class1.RemoveLabels(Class1.Lcontrol);
            Class1.ClearSolutionAndAnswer();
            Class1.Return = false;
            Class1.CreateButtons(Class1.Lcontrol);
            Class1.CreateLabels(Class1.Lcontrol);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Перед вами клетчатое поле, пока пустое. Оно скрывает тот самый рисунок, который вам предстоит расшифровать. По краям поля вы видите цифры. Они показывают количество групп цифр и количество цифр в каждой группе. Например, вы видите запись: 1 3 2. Это означает, что надо сначала заштриховать одну клетку, затем три подряд и в конце две подряд. Между группами цифр обязательно должно быть пустое, незаштрихованное поле. Хотя бы одно.");
        }
    }
}
