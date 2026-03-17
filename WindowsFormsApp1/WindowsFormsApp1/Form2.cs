using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2() => InitializeComponent();

        private void button1_Click(object s, EventArgs e) => textBox1.Text = "1+2+...+10 總和：\r\n55";

        private void button2_Click(object s, EventArgs e)
        {
            int sum = 0; for (int i = 11; i >= 1; i -= 2) sum += i;
            textBox1.Text = $"11+9+...+1 總和：\r\n{sum}";
        }

        private void button3_Click(object s, EventArgs e)
        {
            double sum = 0; for (double i = 0.5; i <= 10; i += 0.5) sum += i;
            textBox1.Text = $"0.5+1+...+10 總和：\r\n{sum}";
        }

        private void button4_Click(object s, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int n))
            {
                long f = 1; for (int i = 1; i <= n; i++) f *= i;
                textBox1.Text = $"{n}! 結果：\r\n{f}";
            }
        }

        private void button5_Click(object s, EventArgs e)
        {
            if (int.TryParse(textBox3.Text, out int n) && n > 0)
            {
                int a = 1, b = 1, r = 1;
                for (int i = 3; i <= n; i++) { r = a + b; a = b; b = r; }
                textBox1.Text = $"費氏第 {n} 項：\r\n{r}";
            }
        }

        private void button6_Click(object s, EventArgs e)
        {
            if (int.TryParse(textBox4.Text, out int st) && int.TryParse(textBox5.Text, out int ed) && int.TryParse(textBox6.Text, out int sp) && sp != 0)
            {
                int sum = 0; if (st > ed && sp > 0) sp = -sp;
                for (int i = st; sp > 0 ? i <= ed : i >= ed; i += sp) sum += i;
                textBox1.Text = $"自訂總和：\r\n{sum}";
            }
        }

        private void button7_Click(object s, EventArgs e) => this.Close(); // 切換按鈕回來了！
    }
}
