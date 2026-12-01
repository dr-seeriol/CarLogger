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
    /// Interaction logic for ModelWindow.xaml
    /// </summary>

    public partial class ModelWindow : Window
    {
        private readonly ILogger _logger;
        private readonly ITime _dateTimeGenerator;

        public ModelWindow(ILogger logger, ITime dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void ButtonSUV_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button SUV was pressed", _dateTimeGenerator);
        }

        private void ButtonTruck_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Truck was pressed", _dateTimeGenerator);
        }

        private void ButtonSedan_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Sedan was pressed", _dateTimeGenerator);
        }

    }
}