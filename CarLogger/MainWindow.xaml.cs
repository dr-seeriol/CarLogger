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

namespace CarLogger
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
        public partial class MainWindow : Window
        {
            
            private readonly ILogger _logger = new MessageBoxLogger();
            private readonly ITime _dateTimeGenerator = new NowTime();

            public MainWindow()
            {
                InitializeComponent();
            }

            private void MakeButton_Click(object sender, RoutedEventArgs e)
            {
                var window = new MakeWindow(_logger, _dateTimeGenerator) { Owner = this };
                window.ShowDialog();
            }

            private void ModelButton_Click(object sender, RoutedEventArgs e)
            {
                var window = new ModelWindow(_logger, _dateTimeGenerator) { Owner = this };
                window.ShowDialog();
            }

            private void YearButton_Click(object sender, RoutedEventArgs e)
            {
                var window = new YearWindow(_logger, _dateTimeGenerator) { Owner = this };
                window.ShowDialog();
            }
        }
    }
