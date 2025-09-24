using System.Diagnostics;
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

namespace GematriaCalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //finished, tested
        public MainWindow()
        {
            InitializeComponent();
        }

        //finished, tested
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InputTextBox.Focus();
        }

        //finished, tested
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int gematria = HebrewGematria.Calculate(InputTextBox.Text);
                MessageBox.Show($"Hebrew gematria: {gematria}", "Calculate", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch(Exception)
            {
                MessageBox.Show("Invalid input.", "Calculate", MessageBoxButton.OK, MessageBoxImage.Warning);
                InputTextBox.Focus();
                InputTextBox.SelectAll();
            }
        }
    }
}