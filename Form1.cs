namespace Cash_Splitter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "";
            label5.Text = "";
            label10.Text = "";
            label20.Text = "";
            label50.Text = "";
            label100.Text = "";
            label200.Text = "";
            label500.Text = "";
            if (maskedTextBox1.Text == "")
            {
                MessageBox.Show("Məbləği daxil edin!", "Xəbərdarlıq!", MessageBoxButtons.OK);
            }
            else
            {
                int cash = int.Parse(maskedTextBox1.Text);
                if (cash > 0)
                {
                    if (cash >= 500)
                    {
                        label500.Text = cash / 500 + " ədəd";
                        cash -= cash / 500 * 500;
                    }
                    if (cash >= 200)
                    {
                        label200.Text = cash / 200 + " ədəd";
                        cash -= cash / 200 * 200;
                    }
                    if (cash >= 100)
                    {
                        label100.Text = cash / 100 + " ədəd";
                        cash -= cash / 100 * 100;
                    }
                    if (cash >= 50)
                    {
                        label50.Text = cash / 50 + " ədəd";
                        cash -= cash / 50 * 50;
                    }
                    if (cash >= 20)
                    {
                        label20.Text = cash / 20 + " ədəd";
                        cash -= cash / 20 * 20;
                    }
                    if (cash >= 10)
                    {
                        label10.Text = cash / 10 + " ədəd";
                        cash -= cash / 10 * 10;
                    }
                    if (cash >= 5)
                    {
                        label5.Text = cash / 5 + " ədəd";
                        cash -= cash / 5 * 5;
                    }
                    if (cash >= 1)
                    {
                        label1.Text = cash / 1 + " ədəd";
                    }
                    label.Text = $"Xırdalanan məbləğ: {maskedTextBox1.Text} AZN";
                    maskedTextBox1.Text = "";
                }
                else
                {
                    MessageBox.Show("Düzgün məbləğ daxil edin!", "Xəbərdarlıq!", MessageBoxButtons.OK);
                }
            }
        }
    }
}
