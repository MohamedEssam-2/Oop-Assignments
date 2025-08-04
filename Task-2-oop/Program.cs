namespace Task_2_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point(3, 4, 6);
            Point p2 = new Point(2, 4, 5);
            Point p3 = new Point(4, 5, 6);
            //Console.WriteLine(p1);
            #region First Project:

            #region Q1
            //Define 3D Point Class and the basic Constructors (use chaining in constructors).
            //Q1 in the Point class 
            #endregion

            #region Q2
            //2- Override the ToString Function to produce this output:
            //Point P = new Point(10, 10, 10);
            //Console.WriteLine(P.ToString());
            #endregion

            #region Q3
            // 3- Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).

            //bool v = true;
            //int temp;
            #region Point 1 
            //Console.WriteLine("Enter the value of x ");
            //do
            //{
            //    v = int.TryParse(Console.ReadLine(), out temp);
            //} while (!v || temp <= 0);
            //p1.x = temp;
            //Console.WriteLine("---------------------------------");

            //Console.WriteLine("Enter the value of y ");
            //do
            //{
            //    v = int.TryParse(Console.ReadLine(), out temp);
            //} while (!v || temp <= 0);
            //p1.y = temp;
            //Console.WriteLine("---------------------------------");

            //Console.WriteLine("Enter the value of z ");
            //do
            //{
            //    v = int.TryParse(Console.ReadLine(), out temp);
            //} while (!v || temp <= 0);
            //p1.z = temp;

            //Console.WriteLine(p1.x);
            //Console.WriteLine(p1.y);
            //Console.WriteLine(p1.z);
            #endregion

            #region Point 2 


            //Console.WriteLine("Enter the value of x ");
            //do
            //{
            //    v = int.TryParse(Console.ReadLine(), out temp);
            //} while (!v || temp <= 0);
            //p2.x = temp;
            //Console.WriteLine("---------------------------------");

            //Console.WriteLine("Enter the value of y ");
            //do
            //{
            //    v = int.TryParse(Console.ReadLine(), out temp);
            //} while (!v || temp <= 0);
            //p2.y = temp;
            //Console.WriteLine("---------------------------------");


            //Console.WriteLine("Enter the value of z ");
            //do
            //{
            //    v = int.TryParse(Console.ReadLine(), out temp);
            //} while (!v || temp <= 0);
            //p2.z = temp;
            //Console.WriteLine("---------------------------------");
            //Console.WriteLine(p2.x);
            //Console.WriteLine(p2.y);
            //Console.WriteLine(p2.z);
            #endregion
            #endregion

            #region Q4
            //Try to use = If(P1 == P2)   Does it work properly? 
            //if (p1 == p2)
            //{
            //    Console.WriteLine("The two points are equal.");
            //}
            //else
            //{
            //    Console.WriteLine("The two points are not equal.");
            //}
            //Does it work properly? 
            //No, it doesn't work properly because the == operator is not defined for the Point class must overload the operator == in the Point class to compare the coordinates of the two points.
            #endregion

            #region Q5
            //Define an array of points and sort this array based on X & Y coordinates.
            //Console.WriteLine("Point");
            //Point[] arr = new Point[3];
            //{
            //    arr[0] = p1;
            //    arr[1] = p2;
            //    arr[2] = p3;
            //}
            //Array.Sort(arr);
            //foreach (var item in arr)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q6
            //Implement ICloneable interface to be able to clone the object.
            // To implement more than one interface.
            //class Point3D : IComparable, ICloneable

            //Console.WriteLine("-----------------------------------------------------");
            //Console.WriteLine("Clone test case ");
            //Point p01 = new Point(1, 2, 3);

            //Console.WriteLine($"value of P01.x before cloning = {p01.x}");
            //Point p02 = (Point)p1.Clone();

            //p02.x = 100;//changing the value of x  in the cloned object   
            //Console.WriteLine("after cloning ");
            //Console.WriteLine($"value of P01.x after cloning = {p01.x}");
            //Console.WriteLine(p01.x);
            //Console.WriteLine($"value of P02.x after cloning = {p02.x}");
            //Console.WriteLine(p02.x); 
            #endregion

            #endregion

            #region  Second Project:
            //Define Class Maths that has four methods: Add, Subtract, Multiply, and Divide, each of them takes two parameters. Call each method in Main ().
            //Console.Write("Addition = ");
            //Console.WriteLine(Maths.Add(p1, p2));
            //Console.Write("Subtruction = ");
            //Console.WriteLine(Maths.Subtract(p1, p2));
            //Console.Write("Multiplication = ");
            //Console.WriteLine(Maths.Multiply(p1, p2));
            //Console.Write("division = ");
            //Console.WriteLine(Maths.Divide(p1, p2));

            #endregion

            #region Third Project:

            #region Q1
            //Define Class Duration To include Three Attributes Hours, Minutes and Seconds. 
            #endregion
            #region Q2
            //Override All System.Object Members (ToString, Equals,GetHasCode) .
            //Duration D0 = new Duration(1, 35, 30);
            //Duration D01 = new Duration(1, 35, 30);
            //Console.WriteLine(D0.ToString());
            //Console.WriteLine($"Hash Code = {D0.GetHashCode()} ");
            //Console.WriteLine($"are they Equal {D0.Equals(D01)}");
            //Console.WriteLine("-----------------------------------------");
            #endregion
            #region Q3
            #region A
            //Duration D1 =new  Duration (1,10,15);
            //D1.ToString();
            //Output: Hours: 1, Minutes: 10, Seconds: 15
            //Duration duration = new Duration(1, 10, 15);
            //duration.ToString();
            //Console.WriteLine("First contractor");
            //Console.WriteLine(duration);
            //Console.WriteLine("-----------------------------------------");
            //#endregion
            //#region B

            ////Duration D1 =new Duration (3600);
            //// D1.ToString();
            ////Output: Hours: 1, Minutes: 0, Seconds: 0
            //Duration D1 = new Duration(3600);
            //D1.ToString();
            //Console.WriteLine("Second contractor");
            //Console.WriteLine(D1);
            //Console.WriteLine("-----------------------------------------");
            //#endregion
            //#region C
            ////Duration D2 =new Duration (7800);
            ////D2.ToString();
            ////Output: Hours: 2, Minutes: 10, Seconds: 0
            //Duration D2 = new Duration(7800);
            //D2.ToString();
            //Console.WriteLine("Third contractor");
            //Console.WriteLine(D2);
            //Console.WriteLine("-----------------------------------------");
            //#endregion
            //#region D
            ////Duration D3 =new Duration (666);
            ////D3.ToString();
            ////Output: Minutes: 11, Seconds: 6
            //Duration D3 = new Duration(666);
            //D3.ToString();
            //Console.WriteLine("Fourth contractor");
            //Console.WriteLine(D3);
            //Console.WriteLine("-----------------------------------------");
            #endregion
            #endregion
            #region Q4
            //Implement All required Operators overloading to enable this Code:

            //D1=1 hour 
            //D2=Hours: 2, Minutes: 10, Seconds: 0

            //  D3 = D1 + D2
            //Console.WriteLine("D3= D1 + D2 : ");
            //D3 = D1 + D2;
            //Console.WriteLine(D3);
            //Console.WriteLine("-----------------------------------------");

            ////D3 = D1 + 7800
            //Console.WriteLine("D3 = D1 + 7800 : ");
            //D3 = D1 + 7800;
            //Console.WriteLine(D3);
            //Console.WriteLine("-----------------------------------------");


            ////D3 = 666 + D3
            //Console.WriteLine("D3 = 666 + D3 : ");
            //D3 = 666 + D3;
            //Console.WriteLine(D3);
            //Console.WriteLine("-----------------------------------------");

            ////D3 = ++D1(Increase One Minute)
            //Console.WriteLine("D3 = ++D1 : ");
            //D3 = ++D1;   //(Increase One Minute)
            //Console.WriteLine(D3);
            //Console.WriteLine("-----------------------------------------");


            //// D3 = --D2(Decrease One Minute)
            //Console.WriteLine("D3 = --D2 : ");
            //D3 = --D2;   //(Decrease One Minute)
            //Console.WriteLine(D3);
            //Console.WriteLine("-----------------------------------------");

            ////D1 = D1 - D2
            //Console.WriteLine("D1 = D1 - D2 :");
            //D1 = D1 - D2;
            //Console.WriteLine("-----------------------------------------");

            //Console.WriteLine($"D1= {D1}");
            //Console.WriteLine($"D2= {D2}");
            //Console.WriteLine("-----------------------------------------");

            ////If(D1 > D2)
            //if (D1 > D2)
            //{
            //    Console.WriteLine("D1 greater than D2");
            //    Console.WriteLine("-----------------------------------------");
            //}
            //else if (D1 < D2)
            //{
            //    Console.WriteLine("D1 less than D2");
            //    Console.WriteLine("-----------------------------------------");
            //}
            //else
            //{
            //    Console.WriteLine("D1 equal to D2");
            //    Console.WriteLine("-----------------------------------------");
            //}

            ////If(D1 <= D2)
            //if (D1 <= D2)
            //{
            //    Console.WriteLine("D1 less than or equal to D2");
            //    Console.WriteLine("-----------------------------------------");
            //}
            //else if (D1 > D2)
            //{
            //    Console.WriteLine("D1 greater than D2");
            //    Console.WriteLine("-----------------------------------------");
            //}
            //else
            //{
            //    Console.WriteLine("D1 equal to D2");
            //    Console.WriteLine("-----------------------------------------");
            //}

            ////If(D1)
            //Console.WriteLine(D1);
            //if (D1)
            //{
            //    Console.WriteLine("D1 is not zero duration.");
            //    Console.WriteLine("-----------------------------------------");
            //}
            //else
            //{
            //    Console.WriteLine("D1 is zero duration.");
            //    Console.WriteLine("-----------------------------------------");
            //}
            ////DateTime Obj = (DateTime) D1
            //Duration D4 = new Duration(3, 15, 0);
            //DateTime Obj = (DateTime)D4;
            //Console.WriteLine($"obj= {Obj}");
            #endregion


            #endregion


        }
    }
}
