using System;
using System.Collections.Generic;
using System.Text;

namespace CarLogger
{
    internal class MidnightTime : ITime
    {
        public DateTime GetLogDateTime()
        {
            DateTime now = DateTime.Now;
            return new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
        }
    }
}
