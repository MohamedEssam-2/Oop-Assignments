using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_oop
{
    internal class Point : IComparable<Point>, ICloneable
    {
        //Define 3D Point Class and the basic Constructors (use chaining in constructors).
        public int x { get; set; }
        public int y { get; set; }
        public int z { get; set; }
        public Point(int x) : this(x, 1, 1)
        {

        }
        public Point(int x, int y) : this(x, y, 1)
        {

        }


        public Point(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        public override string ToString()
        {
            return $"“Point Coordinates:(x = {x}, y= {y}, z= {z})";
        }
        //public static explicit operator int(Point p)
        //{
        //    return p.x + p.y + p.z;
        //}


        public static bool operator ==(Point left, Point right)
        {
            return left.x == right.x && left.y == right.y && left.z == right.z;

        }
        public static bool operator !=(Point left, Point right)
        {
            return left.x != right.x && left.y != right.y && left.z != right.z;

        }
        public int CompareTo(Point other)
        {
            if (x != other.x)
                return x.CompareTo(other.x);
            return y.CompareTo(other.y);
        }
        public object Clone()
        {
            return new Point(x, y, z);
        }
    }


}



