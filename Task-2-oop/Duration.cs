using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_oop
{
    internal class Duration
    {
        public int hours { get; set; }
        public int minutes { get; set; }
        public int seconds { get; set; }

        public Duration()
        {
        }
        public Duration(int totalSeconds)
        {
            hours = totalSeconds / 3600;
            totalSeconds %= 3600;
            minutes = totalSeconds / 60;
            seconds = totalSeconds % 60;
        }
        public Duration(int hours, int minutes, int seconds)
        {
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
        }
     
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Duration other = (Duration)obj;
            return this.hours == other.hours &&
                   this.minutes == other.minutes &&
                   this.seconds == other.seconds;
        }
        public override int GetHashCode()
        {
            return hours.GetHashCode() ^ minutes.GetHashCode() ^ seconds.GetHashCode();
        }
        //or can use 
        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(hours, minutes, seconds);
        //}


        override public string ToString()
        {
            return $"Hours : {hours} , Minutes : {minutes} , Seconds : {seconds} ";
        }


        public static Duration operator +(Duration left, Duration right)
        {
            return new Duration()
            {
                hours = (left?.hours ?? 0) + (right?.hours ?? 0),
                minutes = (left?.minutes ?? 0) + (right?.minutes ?? 0),
                seconds = (left?.seconds ?? 0) + (right?.seconds ?? 0)
            };
        }
        public static Duration operator -(Duration left, Duration right)
        {
            return new Duration()
            {
                hours = (left?.hours ?? 0) - (right?.hours ?? 0),
                minutes = (left?.minutes ?? 0) - (right?.minutes ?? 0),
                seconds = (left?.seconds ?? 0) - (right?.seconds ?? 0)
            };
        }
        public static implicit operator Duration(int totalSeconds)
        {
            int hours = totalSeconds / 3600;
            totalSeconds %= 3600;
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return new Duration
            {
                hours = hours,
                minutes = minutes,
                seconds = seconds
            };
        }
        public static Duration operator ++(Duration d)
        {
            return new Duration
            {
                hours = d?.hours ?? 0,
                minutes = d?.minutes + 1 ?? 0,
                seconds = d?.seconds ?? 0
            };
        }
        public static Duration operator --(Duration d)
        {
            return new Duration
            {
                hours = d?.hours ?? 0,
                minutes = d?.minutes - 1 ?? 0,
                seconds = d?.seconds ?? 0
            };
        }
        public static bool operator >(Duration left, Duration right)
        {
            if (left.hours != right.hours)
                return left.hours > right.hours;

            if (left.minutes != right.minutes)
                return left.minutes > right.minutes;

            return left.seconds > right.seconds;
        }

        public static bool operator <(Duration left, Duration right)
        {
            if (left.hours != right.hours)
                return left.hours < right.hours;

            if (left.minutes != right.minutes)
                return left.minutes < right.minutes;

            return left.seconds < right.seconds;
        }
        public static bool operator >=(Duration left, Duration right)
        {
            return left > right || left == right;
        }
        public static bool operator <=(Duration left, Duration right)
        {
            return left < right || left == right;
        }
        public static explicit operator int(Duration d)
        {
            return d.hours * 3600 + d.minutes * 60 + d.seconds;
        }


        public static bool operator true(Duration d)
        {
            return d > 0;
        }

   
        public static bool operator false(Duration d)
        {
            return d <= 0;
        }

        //DateTime(int year, int month, int day, int hour, int minute, int second)
        public static explicit operator DateTime(Duration d)
        {
            return new DateTime(2004, 9, 1, d.hours, d.minutes, d.seconds);
        }

    }
}
