using System;
using System.Windows.Forms;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();
        private void button1_Click(object sender, EventArgs e) { textBox1.Clear(); for (int i = 0; i < 10; i++) textBox1.Text += "哈瞜\r\n"; }
        private void button2_Click(object sender, EventArgs e) { textBox1.Clear(); for (int i = 0; i < 8; i++) { for (int j = 0; j < 12; j++) textBox1.Text += "■"; textBox1.Text += "\r\n"; } }
        private void button3_Click(object sender, EventArgs e) => textBox1.Clear();
        private void button4_Click(object sender, EventArgs e) { this.Hide(); Form2 f2 = new Form2(); f2.FormClosed += (s, args) => this.Show(); f2.Show(); }
    }
}