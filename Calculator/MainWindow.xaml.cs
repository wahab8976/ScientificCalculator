using System;
using System.Windows;
using System.Windows.Controls;

namespace Calculator
{
    public partial class MainWindow : Window
    {
        private double firstNumber = 0;       // Stores first operand
        private string operation = "";        // Stores current operator
        private bool isNewEntry = true;       // Flag for new number entry

        public MainWindow()
        {
            InitializeComponent();
        }

        // NUMBERS 0–9 and decimal 
        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string value = btn.Content.ToString();

            if (isNewEntry || Display.Text == "0")
            {
                Display.Text = value;
                isNewEntry = false;
            }
            else
            {
                Display.Text += value;
            }
        }

        //  OPERATORS + − × ÷ %
        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            operation = btn.Content.ToString();

            // Store the first number
            if (double.TryParse(Display.Text, out double num))
            {
                firstNumber = num;
            }
            isNewEntry = true;
        }

        // EQUALS (=)
        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(Display.Text, out double secondNumber))
                return;

            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "−": result = firstNumber - secondNumber; break;
                case "×": result = firstNumber * secondNumber; break;
                case "÷":
                    if (secondNumber != 0) result = firstNumber / secondNumber;
                    else
                    {
                        Display.Text = "Error";
                        isNewEntry = true;
                        return;
                    }
                    break;
                case "%": result = firstNumber * secondNumber / 100; break;
            }

            Display.Text = result.ToString();
            isNewEntry = true;
        }

        //  CLEAR (AC) 
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
            firstNumber = 0;
            operation = "";
            isNewEntry = true;
        }

        //  PLUS/MINUS (+/-) 
        private void PlusMinus_Click(object sender, RoutedEventArgs e)
        {
            if (Display.Text.StartsWith("-"))
                Display.Text = Display.Text.Substring(1);
            else if (Display.Text != "0")
                Display.Text = "-" + Display.Text;
        }

        // SCIENTIFIC FUNCTIONS 
        private void SciFunc_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string func = btn.Content.ToString();

            if (!double.TryParse(Display.Text, out double input))
                return;

            double result = 0;

            switch (func)
            {
                case "sin": result = Math.Sin(input * Math.PI / 180); break; // Degrees to radians
                case "cos": result = Math.Cos(input * Math.PI / 180); break;
                case "tan": result = Math.Tan(input * Math.PI / 180); break;
                case "log": result = input > 0 ? Math.Log10(input) : double.NaN; break;
                case "ln": result = input > 0 ? Math.Log(input) : double.NaN; break;
                case "√": result = input >= 0 ? Math.Sqrt(input) : double.NaN; break;
                case "x²": result = input * input; break;
                case "1/x":
                    if (input != 0) result = 1 / input;
                    else
                    {
                        Display.Text = "Error";
                        isNewEntry = true;
                        return;
                    }
                    break;
            }

            Display.Text = result.ToString();
            isNewEntry = true;
        }
    }
}
