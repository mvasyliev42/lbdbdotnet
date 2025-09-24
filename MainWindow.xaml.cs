using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp3.Data;
using WpfApp3.Models;

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private double firstOperand = 0;
        private string? pendingOperator = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            DisplayTextBox.Text += btn.Content.ToString();
        }


        private void Button_Plus(object sender, RoutedEventArgs e)
        {
            firstOperand = Convert.ToDouble(DisplayTextBox.Text);
            pendingOperator = "+";
            DisplayTextBox.Text = "";
        }

        private void Button_Minus(object sender, RoutedEventArgs e)
        {
            firstOperand = Convert.ToDouble(DisplayTextBox.Text);
            pendingOperator = "-";
            DisplayTextBox.Text = "";
        }

        private void Button_Multiplication(object sender, RoutedEventArgs e)
        {
            firstOperand = Convert.ToDouble(DisplayTextBox.Text);
            pendingOperator = "*";
            DisplayTextBox.Text = "";
        }

        private void Button_Division(object sender, RoutedEventArgs e)
        {
            firstOperand = Convert.ToDouble(DisplayTextBox.Text);
            pendingOperator = "/";
            DisplayTextBox.Text = "";
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            double result = 0;

            switch (pendingOperator)
            {
                case "+":
                    result = firstOperand + Convert.ToDouble(DisplayTextBox.Text);
                    break;
                case "-":
                    result = firstOperand - Convert.ToDouble(DisplayTextBox.Text);
                    break;
                case "*":
                    result = firstOperand * Convert.ToDouble(DisplayTextBox.Text);
                    break;
                case "/":
                    if(DisplayTextBox.Text == "0")
                    {
                        result = firstOperand;
                    }
                    else
                    {
                        result = firstOperand / Convert.ToDouble(DisplayTextBox.Text);
                    }
                    break;
            }


            DisplayTextBox.Text = Convert.ToString(result);

            firstOperand = result;
            pendingOperator = null;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            firstOperand = 0;
            pendingOperator = null;
            DisplayTextBox.Text = "";
        }


    }
}