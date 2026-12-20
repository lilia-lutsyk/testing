using AnalaizerClassLibrary;
using CalcClassBr;
using ErrorLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GraphInterface
{
    public partial class Form1 : Form
    {
        public static string expression = null;
        int memory = 0;
        string result = "0";
        private bool nonNumberEntered = false;
        int timercount = 0;
        bool IstimeOut = false;
        char sign = ' ';

        public Form1()
        {
            InitializeComponent();
        }

        private void AppendToExpression(string text)
        {
            int selStart = textBoxExpression.SelectionStart;
            textBoxExpression.Text = textBoxExpression.Text.Insert(selStart, text);
            textBoxExpression.SelectionStart = selStart + text.Length;
            textBoxExpression.Focus();
            IstimeOut = false;
        }

        private void button1_Click(object sender, EventArgs e) => AppendToExpression("1");
        private void button2_Click(object sender, EventArgs e) => AppendToExpression("2");
        private void button3_Click(object sender, EventArgs e) => AppendToExpression("3");
        private void button4_Click(object sender, EventArgs e) => AppendToExpression("4");
        private void button5_Click(object sender, EventArgs e) => AppendToExpression("5");
        private void button6_Click(object sender, EventArgs e) => AppendToExpression("6");
        private void button7_Click(object sender, EventArgs e) => AppendToExpression("7");
        private void button8_Click(object sender, EventArgs e) => AppendToExpression("8");
        private void button9_Click(object sender, EventArgs e) => AppendToExpression("9");
        private void button0_Click(object sender, EventArgs e) => AppendToExpression("0");

        private void buttonABS_Click(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            timercount = 0;
            timer1.Start();

            string txt = textBoxExpression.Text;
            if (string.IsNullOrEmpty(txt))
            {
                AppendToExpression("m");
                return;
            }

            if (IstimeOut == false)
            {
                int count = 0;
                char temp = txt[txt.Length - 1];
                bool check = isNumber(temp);
                string numberToConvert = "";
                sign = ' ';

                if (check)
                {
                    count++;
                    numberToConvert += temp;
                    while (check && txt.Length > count)
                    {
                        int from = txt.Length - count - 1;
                        temp = txt[from];
                        check = isNumber(temp);
                        if (check)
                        {
                            numberToConvert = temp + numberToConvert;
                            count++;
                        }
                        else
                        {
                            sign = temp;
                        }
                    }
                }

                if (check == false && count == 0)
                {
                    char lastChar = txt[txt.Length - 1];
                    if (lastChar == 'm')
                        textBoxExpression.Text = txt.Substring(0, txt.Length - 1) + "p";
                    else if (lastChar == 'p')
                        textBoxExpression.Text = txt.Substring(0, txt.Length - 1) + "m";
                    else
                        AppendToExpression("m");
                    return;
                }

                if (sign == '*' || sign == '/' || sign == '(' || sign == ' ')
                {
                    textBoxExpression.Text = txt.Substring(0, txt.Length - count) + "m" + numberToConvert;
                }
                else if (sign == '+' || sign == 'p')
                {
                    textBoxExpression.Text = txt.Substring(0, txt.Length - count - 1) + "m" + numberToConvert;
                }
                else if (sign == '-' || sign == 'm')
                {
                    textBoxExpression.Text = txt.Substring(0, txt.Length - count - 1) + "p" + numberToConvert;
                }
                else if (sign == ')')
                {
                    AppendToExpression("*m");
                }
            }
            else
            {
                AppendToExpression("m");
                timer1.Stop();
                timercount = 0;
                IstimeOut = false;
            }
        }

        private bool isNumber(char number)
        {
            return number >= '0' && number <= '9';
        }

        private void buttonDiv_Click(object sender, EventArgs e) => AppendToExpression("/");
        private void buttonMult_Click(object sender, EventArgs e) => AppendToExpression("*");
        private void buttonSub_Click(object sender, EventArgs e) => AppendToExpression("-");
        private void buttonAdd_Click(object sender, EventArgs e) => AppendToExpression("+");

        private void buttonMR_Click(object sender, EventArgs e)
        {
            if (textBoxExpression.Text == "")
                textBoxExpression.Text += memory.ToString();
            else if (textBoxExpression.Text.Length > 0)
            {
                bool checkNumber = isNumber(textBoxExpression.Text.Last());
                if (checkNumber == false)
                    textBoxExpression.Text += memory.ToString();
            }
            label2.Text = "Memory";
            textBoxResult.Text = memory.ToString();
        }

        private void buttonMPlus_Click(object sender, EventArgs e)
        {
            buttonEqual_Click(sender, e);
            int checkResult = 0;
            if (result == "")
                memory += 0;
            else
            {
                bool parsed = int.TryParse(result, out checkResult);
                if (parsed)
                {
                    if ((long)checkResult + memory >= int.MaxValue || (long)checkResult + memory <= int.MinValue ||
                        checkResult >= int.MaxValue || checkResult <= int.MinValue)
                        MessageBox.Show(ErrorsExpression.ERROR_06);
                    else
                        memory += checkResult;
                }
                else
                {
                    MessageBox.Show("Error code can't be written into memory!");
                }
            }
        }

        private void buttonMC_Click(object sender, EventArgs e)
        {
            memory = 0;
            textBoxResult.Text = "";
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {
            label2.Text = "Result";
            timercount = 0;
            IstimeOut = false;

            try
            {
                AnalaizerClass.expression = textBoxExpression.Text;
                string results = AnalaizerClass.Estimate();

                if (!string.IsNullOrEmpty(results) && results.StartsWith("&"))
                {
                    string cleanError = results.TrimStart('&');
                    this.textBoxResult.ForeColor = Color.Red;
                    this.textBoxResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
                    this.textBoxResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
                    this.textBoxResult.Text = cleanError;

                    throw new InvalidOperationException(cleanError);
                }
                else
                {
                    this.textBoxResult.ForeColor = Color.Blue;
                    this.textBoxResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
                    this.textBoxResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
                    this.textBoxResult.Text = results;
                }
            }
            catch (Exception ex)
            {
                this.textBoxResult.ForeColor = Color.Red;
                this.textBoxResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
                this.textBoxResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
                this.textBoxResult.Text = ex.Message;
            }
        }

        private void buttonOpenBracket_Click(object sender, EventArgs e)
        {
            IstimeOut = false;
            if (!string.IsNullOrEmpty(textBoxExpression.Text))
            {
                char znak = textBoxExpression.Text.Last();
                if (!isNumber(znak))
                    AppendToExpression("(");
                else
                    AppendToExpression("*(");
            }
            else
            {
                AppendToExpression("(");
            }
        }

        private void buttonCloseBracket_Click(object sender, EventArgs e) => AppendToExpression(")");

        private void buttonBS_Click(object sender, EventArgs e)
        {
            if (textBoxExpression.Text.Length == 1)
            {
                textBoxExpression.Text = "";
            }
            else if (textBoxExpression.Text.Length > 1)
            {
                textBoxExpression.Text = textBoxExpression.Text.Substring(0, textBoxExpression.Text.Length - 1);
            }
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            textBoxExpression.Text = string.Empty;
            textBoxResult.Text = string.Empty;
        }

        private void buttonMod_Click(object sender, EventArgs e) => AppendToExpression("mod");

        private void textBoxExpression_TextChanged(object sender, EventArgs e)
        {
            expression = textBoxExpression.Text;
            bool checkNumber = false;
            foreach (char item in textBoxExpression.Text)
            {
                checkNumber = isNumber(item);
            }
            if (checkNumber || textBoxExpression.Text == "")
            {
                sign = ' ';
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                buttonEqual_Click(sender, e);
                return;
            }

            bool isDigit = (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) ||
                           (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9);

            bool isAllowedSymbolOrLetter =
                e.KeyCode == Keys.Back ||
                e.KeyCode == Keys.Space ||
                e.KeyCode == Keys.OemMinus ||
                e.KeyCode == Keys.Subtract ||
                e.KeyCode == Keys.Oemplus ||
                e.KeyCode == Keys.Add ||
                e.KeyCode == Keys.Multiply ||
                e.KeyCode == Keys.Divide ||
                e.KeyCode == Keys.OemQuestion ||
                e.KeyCode == Keys.OemBackslash ||
                e.KeyCode == Keys.OemOpenBrackets ||
                e.KeyCode == Keys.OemCloseBrackets ||
                e.KeyCode == Keys.M ||
                e.KeyCode == Keys.P ||
                e.KeyCode == Keys.O ||
                e.KeyCode == Keys.D;

            if (!isDigit && !isAllowedSymbolOrLetter)
            {
                nonNumberEntered = true;
            }
        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {
            result = textBoxResult.Text;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered)
            {
                e.Handled = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timercount < 3)
            {
                IstimeOut = false;
                timercount++;
                this.Text = timercount.ToString();
            }
            else if (timercount == 3)
            {
                IstimeOut = true;
                timer1.Stop();
                timercount = 0;
            }
            else
            {
                timer1.Stop();
                timercount = 0;
                IstimeOut = false;
            }
        }
    }
}