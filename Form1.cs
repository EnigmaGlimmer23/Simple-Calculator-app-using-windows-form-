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
 
 

namespace calculator
{
    public partial class Form1 : Form
    {
        Double resultValue = 0;
        string operation = "";
        bool operatioPerformed = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void button_click(object sender, EventArgs e)
        {
            if ((textBox_display.Text == "0")||(operatioPerformed))
            {
                textBox_display.Clear();
                 
               
            }
            operatioPerformed = false;
            Button button = (Button)sender;
            if (button.Text ==".")
            {
                if (!textBox_display.Text.Contains("."))
                {
                    textBox_display.Text = textBox_display.Text + button.Text;
                }
                
            }
            else
            {
                textBox_display.Text = textBox_display.Text + button.Text;
            }
            
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (resultValue != 0)
            {
 
                btnEquel.PerformClick();
                operation = button.Text;   
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }
            else
            {
                operation = button.Text;
                resultValue = double.Parse(textBox_display.Text);
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }

        }

        private void buttonSubtrac_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (resultValue != 0)
            {
                btnEquel.PerformClick();
                operation = button.Text;
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }
            else
            {
                operation = button.Text;
                resultValue = double.Parse(textBox_display.Text);
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }

        }

        private void buttonMultification_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (resultValue != 0)
            {
                btnEquel.PerformClick();
                operation = button.Text;
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }
            else
            {
                operation = button.Text;
                resultValue = double.Parse(textBox_display.Text);
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }

        }

        private void buttonDivision_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (resultValue != 0)
            {
                btnEquel.PerformClick();
                operation = button.Text;
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }
            else
            {
                operation = button.Text;
                resultValue = double.Parse(textBox_display.Text);
                label1.Text = resultValue + " " + operation;
                operatioPerformed = true;
            }

        }

        //private void operationClick(object sender, EventArgs e)
        //{
        //    Button button = (Button)sender;
        //    if (resultValue != 0)
        //    {

        //        operation = button.Text;
        //        //btnEquel.PerformClick();
        //        label1.Text = resultValue + " " + operation;
        //        operatioPerformed = true;
        //    }
        //    else
        //    {
        //        operation = button.Text;
        //        resultValue = Double.Parse(textBox_display.Text);
        //        label1.Text = resultValue + " " + operation;
        //        operatioPerformed = true;
        //    }

        //}

        private void buttonCE_Click(object sender, EventArgs e)
        {
            textBox_display.Text = "0";
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            textBox_display.Text = "0";
            resultValue = 0;
            label1.Text = "";
        }

        private void btnEquel_Click(object sender, EventArgs e)
        {
            try
            {
                if (operation == "+")
                { 
                    textBox_display.Text = (resultValue + double.Parse(textBox_display.Text)).ToString();
                }
                else if (operation == "-")
                {
                    textBox_display.Text = (resultValue - double.Parse(textBox_display.Text)).ToString();
                }
                else if (operation == "×")
                {
                    textBox_display.Text = (resultValue * double.Parse(textBox_display.Text)).ToString();
                }
                else if (operation== "÷")
                {
                    textBox_display.Text = (resultValue / double.Parse(textBox_display.Text)).ToString();
                }
                resultValue = double.Parse(textBox_display.Text);
                operation ="";
                label1.Text = "";
                //switch (operation)
                //{
                //    case "+":
                //        textBox_display.Text = (resultValue + double.Parse(textBox_display.Text)).ToString();
                //        break;

                //    case "-":
                //        textBox_display.Text = (resultValue - double.Parse(textBox_display.Text)).ToString();
                //        break;

                //    case "×":
                //        textBox_display.Text = (resultValue * double.Parse(textBox_display.Text)).ToString();
                //        break;

                //    case "÷":
                //        if (double.Parse(textBox_display.Text) != 0)
                //        {
                //            textBox_display.Text = (resultValue / double.Parse(textBox_display.Text)).ToString();
                //        }
                //        else
                //        {
                //            textBox_display.Text = "Cannot divide by zero!";
                //        }
                //        break;
                //    default:
                //        break;

                //}


            }
            catch (FormatException)
            {

                textBox_display.Text = "Cannot divide by zero!";  
            }
            
        }
 
        private void btnBackSpace_Click_1(object sender, EventArgs e)
        {
            if (textBox_display.Text.Length > 0)
                textBox_display.Text = textBox_display.Text.Substring(0, textBox_display.Text.Length - 1);
            if (textBox_display.Text == "")
                textBox_display.Text = "0";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            
            switch (e.KeyCode)
            {
                case Keys.D0:
                    button0.PerformClick();
                    break;
                case Keys.D1:
                        button1.PerformClick();
                    break;
                case Keys.D2:
                    button2.PerformClick();
                    break;
                case Keys.D3:
                    button3.PerformClick();
                    break;
                case Keys.D4:
                    button4.PerformClick();
                    break;
                case Keys.D5:
                    button5.PerformClick();
                    break;
                case Keys.D6:
                    button6.PerformClick();
                    break;
                case Keys.D7:
                    button7.PerformClick();
                    break;
                case Keys.D8:
                    button8.PerformClick();
                    break;
                case Keys.D9:
                    button9.PerformClick();
                    break;
                //Operation Buttons 
                case Keys.Divide:
                    buttonDivision.PerformClick();
                    break;
                case Keys.Multiply:
                    buttonMultification.PerformClick();
                    break;
                case Keys.Subtract:
                    buttonSubtrac.PerformClick();
                    break;
                case Keys.Add:
                    buttonAdd.PerformClick();
                    break;
                default:
                    break;

            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode) 
            {
                case Keys.Enter:
                    btnEquel.PerformClick();
                    break;
                default:
                    break;
            }

        }

       
    }
}
