using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3_oop.Part_2
{
    internal class Rectangle : IRectangle
    {
        public int area { get; set; }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle with area: {area}");
        }
        public Rectangle(int area)
        {
            this.area = area;
        }
    }
}
