using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_oop
{
    internal class Maths
    {
        //Define Class Maths that has four methods: Add, Subtract, Multiply, and Divide, each of them takes two parameters. Call each method in Main ().
        public static int Add(Point p1, Point p2)
        {
            return p1.x + p2.x + p1.y + p2.y + p1.z + p2.z;

        }
        public static int Subtract(Point p1, Point p2)
        {
            return (p1.x - p2.x) + (p1.y - p2.y) + (p1.z - p2.z);
        }
        public static int Multiply(Point p1, Point p2)
        {
            return (p1.x * p2.x) + (p1.y * p2.y) + (p1.z * p2.z);
        }
        public static double Divide(Point p1, Point p2)
        {
            if (p2.x == 0 || p2.y == 0 || p2.z == 0)
            {
                Console.WriteLine("Cannot divide by zero.");
                return -1;
            }
            return (double)(p1.x / p2.x + p1.y / p2.y + p1.z / p2.z);
        }
    }
}
