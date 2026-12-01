using System;
using System.Collections.Generic;
using System.Text;

namespace CarLogger
{
    public interface ILogger
    {
        void LogMessage(string message, ITime dt);
    }
}
