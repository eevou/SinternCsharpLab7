using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab07
{
    internal class HireDate
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HireDate()
        {
            Day = 1;
            Month = 1;
            Year = 2024;
        }

        public HireDate(int _Day , int _Month , int _Year) 
        {
            Day = _Day;
            Month = _Month;
            Year = _Year;
            
        }

        public override string ToString()
        {
            return $"{Day}/{Month}/{Year}";
        }
        public int CompareTo(object? obj)
        {
            HireDate right = obj as HireDate;
            if (right == null) return 1;

            int result = this.Year.CompareTo(right.Year);
            if (result == 0)
            {
                result = this.Month.CompareTo(right.Month);
                if (result == 0)
                {
                    result = this.Day.CompareTo(right.Day);
                }
            }
            return result;
        }
    }
}
