using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace CarLogger
{
    internal class TraceLogger : ILogger
    {
        public void LogMessage(string message, ITime dt)
        {
            Debug.WriteLine($"{message} at {dt.GetLogDateTime()}");
        }
    }
}
