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
    /// Interaction logic for MakeWindow.xaml
    /// </summary>
    public partial class MakeWindow : Window
    {
        private readonly ILogger _logger;
        private readonly ITime _dateTimeGenerator;

        public MakeWindow(ILogger logger, ITime dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void ButtonToyota_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Toyota was pressed", _dateTimeGenerator);
        }

        private void ButtonFord_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Ford was pressed", _dateTimeGenerator);
        }

        private void ButtonHonda_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Honda was pressed", _dateTimeGenerator);
        }
    }
}

