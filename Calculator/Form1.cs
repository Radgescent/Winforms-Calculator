namespace Calculator
{
    public partial class Form1 : Form
    {
        double firstOperand = 0;
        string operation = "";
        bool start_new_number = true;

        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
            textBox1.TextAlign = HorizontalAlignment.Right;
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            string digit = b.Text;
            if (start_new_number)
            {
                textBox1.Text = digit;
                start_new_number = false;
            }
            else
            {
                textBox1.Text += digit;
            }
        }

        private void dot_Click(object sender, EventArgs e)
        {
            if (start_new_number)
            {
                textBox1.Text = "0.";
                start_new_number = false;
            }
            else if (!textBox1.Text.Contains("."))
            {
                textBox1.Text += ".";
            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            firstOperand = 0;
            operation = "";
            start_new_number = true;
        }

        private void backspace_Click(object sender, EventArgs e)
        {
            if (start_new_number)
            {
                textBox1.Text = "0";
                return;
            }

            string currentText = textBox1.Text;
            if (currentText.Length > 1)
            {
                textBox1.Text = currentText.Substring(0, currentText.Length - 1);
            }
            else
            {
                textBox1.Text = "0";
                start_new_number = true;
            }
        }

        private void operator_Click(object sender, EventArgs e)
        {
            operation = ((Button)sender).Text;
            if (double.TryParse(textBox1.Text, out firstOperand))
            {
                start_new_number = true;
            }
        }

        private void equals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operation))
                return;

            if (!double.TryParse(textBox1.Text, out double secondOperand))
            {
                MessageBox.Show("Invalid input");
                return;
            }

            double result = Calculate(firstOperand, secondOperand, operation);

            if (double.IsNaN(result))
            {
                textBox1.Text = "Undefined";
            }
            else
            {
                // Show as int if whole number, else as double
                if (result == (int)result)
                    textBox1.Text = ((int)result).ToString();
                else
                    textBox1.Text = result.ToString();
            }

            start_new_number = true;
        }

        private double Calculate(double operand1, double operand2, string op)
        {
            return op switch
            {
                "+" => operand1 + operand2,
                "-" => operand1 - operand2,
                "*" => operand1 * operand2,
                "/" => operand2 == 0 ? double.NaN : operand1 / operand2,
                _ => 0,
            };
        }
    }
}