using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace CarLogger
{
    internal class MessageBoxLogger : ILogger
    {
        public void LogMessage(string message, ITime dt)
        {
            MessageBox.Show($"{message} at {dt.GetLogDateTime()}");
        }
    }
}
