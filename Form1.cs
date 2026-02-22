namespace Captcha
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
            string[] sembol1 = { "a", "b", "c", "d", "e", "f", "g", "h", "ý", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
            string[] sembol2 = { "!", "+", "*", "?", ".", "/", "%", "&", "|" };
            string[] sembol3 = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

            Random r = new Random();
            int s1, s2, s3, s4, s5;
            s1 = r.Next(0, sembol1.Length);
            s2 = r.Next(0, sembol2.Length);
            s3 = r.Next(0, sembol3.Length);
            s4 = r.Next(0, 100);
            s5 = r.Next(0, 100);

            label1.Text = sembol1[s1].ToString() + sembol2[s2].ToString() + sembol3[s3].ToString() + s4.ToString() + s5.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == label1.Text)
            {
                MessageBox.Show("succesfuly");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
    }
}