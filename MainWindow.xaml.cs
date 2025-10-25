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

namespace Calc2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void addBtn_Click(object sender, RoutedEventArgs e)
        {

            int num1 = int.Parse(num1val.Text);
            int num2 = int.Parse(num2val.Text);

            int result = num1 + num2;

            resulttxt.Text = result.ToString();

        }

        private void subtractBtn_Click(object sender, RoutedEventArgs e)
        {

            int num1 = int.Parse(num1val.Text);
            int num2 = int.Parse(num2val.Text);

            int result = num1 - num2;

            resulttxt.Text = result.ToString();

        }

        private void multiplyBtn_Click(object sender, RoutedEventArgs e)
        {

            int num1 = int.Parse(num1val.Text);
            int num2 = int.Parse(num2val.Text);

            int result = num1 * num2;

            resulttxt.Text = result.ToString();

        }

        private void divideBtn_Click(object sender, RoutedEventArgs e)
        {

            int num1 = int.Parse(num1val.Text);
            int num2 = int.Parse(num2val.Text);

            if (num2 != 0)
            {
                int result = num1 / num2;

                resulttxt.Text = result.ToString();
            }
            else
            {
                resulttxt.Text = "Error: Cannot divide by zero!";
            }

        }
    }
}