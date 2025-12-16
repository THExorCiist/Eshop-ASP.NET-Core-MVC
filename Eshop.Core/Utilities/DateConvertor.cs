using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eshop.Core.Utilities
{
    public static class DateConvertor
    {
        public static string Shamsi(this DateTime date)
        {
            PersianCalendar persian = new PersianCalendar();
            return persian.GetYear(date) + "/" +
                persian.GetMonth(date).ToString("00") + "/" +
                persian.GetDayOfMonth(date).ToString("00");

        }
    }
}
