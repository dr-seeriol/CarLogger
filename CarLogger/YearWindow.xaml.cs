using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CarLogger
{
    /// <summary>
    /// Interaction logic for YearWindow.xaml
    /// </summary>
    public partial class YearWindow : Window
    {
        private readonly ILogger _logger;
        private readonly ITime _dateTimeGenerator;

        public YearWindow(ILogger logger, ITime dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void Button2024_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2024 was pressed", _dateTimeGenerator);
        }

        private void Button2025_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2025 was pressed", _dateTimeGenerator);
        }

        private void Button2026_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2026 was pressed", _dateTimeGenerator);
        }
    }
}
