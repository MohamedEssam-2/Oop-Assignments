using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3_oop.Part_2
{
    internal class Circle: ICircle
    {
        public int area { get; set; }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle with area: {area}");
        }
        public Circle(int area)
        {
            this.area = area;
        }
    }
  
}
