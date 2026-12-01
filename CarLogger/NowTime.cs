using System;
using System.Collections.Generic;
using System.Text;

namespace CarLogger
{
    internal class NowTime : ITime
    {
        public DateTime GetLogDateTime() => DateTime.Now;
    }
}
