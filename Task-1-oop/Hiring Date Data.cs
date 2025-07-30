using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Task_1_oop
{
    internal class Hiring_Date_Data
    {
        // Develop a Class to represent the Hiring Date Data:
        //consisting of fields to hold the day, month and Years.

        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public Hiring_Date_Data(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }
        public override string ToString()
        {
            return $"{Day}/{Month}/{Year}";
        }
    }
}
