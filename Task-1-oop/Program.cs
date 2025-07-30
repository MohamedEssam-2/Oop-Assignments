using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.Cryptography;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Task_1_oop.Program;

namespace Task_1_oop
{
    internal class Program
    {
        #region Enum Q1
        //enum WeekDays
        //{
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday,
        //    Saturday,
        //    Sunday
        //} 
        #endregion

        #region Struct Q2
        //struct Person
        //{
        //    public string Name;
        //    public int Age;
        //}
        #endregion

        #region Enum Q3
        //enum Season
        //{
        //    Spring,   // March to May
        //    Summer,   // June to August
        //    Autumn,   // September to November
        //    Winter    // December to February
        //} 
        #endregion

        #region Enum Q4
        //[Flags]
        //enum Permissions
        //{
        //    Read = 1,
        //    Write = 2,
        //    Delete = 4,
        //    Execute = 8,
        //}
        // class User
        //{
        //    public string? Name { get; set; }
        //    public int id{ get; set; }
        //    public Permissions permissions { get; set; }
        //}
        #endregion

        #region Enum Q5
        //enum Colors
        //{
        //    Red,
        //    Green,
        //    Blue
        //}
        #endregion

        #region Struct Q6
        //public struct Point
        //{
        //    public int x;
        //    public int y;
        //}

        //public static void Calc_distance(Point a , Point b,out int dx,out int dy  )
        //{
        //     dx = a.x - b.x;
        //     dy = a.y - b.y;

        //}
        #endregion

        #region Struct Q7
        //struct Person
        //{
        //    public string Name;
        //    public int Age;
        //}
        #endregion

        // Part 02 :Encapsulation
        #region Enum Q4 in part 2 
        // Assign the following security privileges to the employee(guest, Developer, secretary and DBA) in a form of Enum
        //public enum SecurityLevel
        //{
        //    Guest,
        //    Developer,
        //    Secretary,
        //    DBA ,
        //    SecurityOfficer //add this to the enum from q6
        //}

        #endregion
        static void Main(string[] args)
        {
            //Part 01 Enum and Struct

            #region Q1
            //Create an enum called "WeekDays" with the days of the week (Monday to Sunday) as its members. Then, write a C# program that prints out all the days of the week using this enum.

            //Console.WriteLine("Days of the Week:");
            //foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(day);
            //}

            #endregion


            #region Q2
            //Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" objects and populate it with data. Then, write a C# program to display the details of all the persons in the array.

            //Person p = new Person();
            //Person[] p1 = new Person[3];

            //for (int i = 0; i < p1.Length; i++)
            //{
            //    Console.WriteLine($"Please enter the Name of person Name {i+1}  ");
            //    p.Name = Console.ReadLine()!;

            //    bool isvalid;
            //    do
            //    {
            //        Console.WriteLine($"Please enter the Age of person number {i + 1}");
            //         isvalid = int.TryParse(Console.ReadLine(), out p.Age);
            //    }
            //    while (!isvalid );

            //    p1[i] = p;
            //    Console.WriteLine("----------------------------------------------");
            //}

            //Console.WriteLine("Person data in the array: ");
            //for (int i = 0; i < p1.Length; i++)
            //{
            //    Console.WriteLine($"Person data = {p1[i].Name}, {p1[i].Age}");
            //}
            #endregion


            #region Q3
            //Create an enum called "Season" with the four seasons(Spring, Summer, Autumn, Winter) as its members.Write a C# program that takes a season name as input from the user and displays the corresponding month range for that season. Note range for seasons ( spring march to may , summer june to august , autumn September to November , winter December to February)
            //Season season;
            //bool v = Enum.TryParse(Console.ReadLine(), ignoreCase: true ,out season);


            //if (v)
            //{
            //    switch (season)
            //    {
            //        case Season.Spring:
            //            Console.WriteLine("Spring: March to May");
            //            break;

            //        case Season.Summer:
            //            Console.WriteLine("Summer: June to August:");
            //            break;

            //        case Season.Autumn:
            //            Console.WriteLine("Autumn: September to November:");
            //            break;

            //        case Season.Winter:
            //            Console.WriteLine("Winter: December to February");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season name.");
            //}
            #endregion

            #region Q4
            // 4- Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.
            //Create Variable from previous Enum to Add and Remove Permission from variable, check if specific Permission is existed inside variable

            //User user = new User();
            //user.permissions = (Permissions)3; //Read = 1,  Write = 2 , total= 3
            //user.permissions ^= Permissions.Delete; // add Delete permission
            //Console.Write("the permissions that the user have =  ");
            //Console.WriteLine(user.permissions);
            //Console.Write("after delete =  ");
            //user.permissions ^= Permissions.Delete; // remove Delete permission
            //Console.WriteLine(user.permissions);

            //user.permissions &= Permissions.Execute; 
            //if((user.permissions & Permissions.Execute) == Permissions.Execute)
            //{
            //    Console.WriteLine("The user has Execute permission.");
            //}
            //else
            //{
            //    Console.WriteLine("The user does not have Execute permission.");
            //}

            //Console.WriteLine("-----------------------------------------------");

            //Another way to check exist of the permission  

            //Console.Write("check exist of the delete permission ");
            //user.permissions |= Permissions.Delete; // add or remove( if it found ) Delete permission
            //Console.WriteLine(user.permissions);

            #endregion


            #region Q5
            //5.Create an enum called "Colors" with the basic colors(Red, Green, Blue) as its members.Write a C# program that takes a color name as input from the user and displays a message indicating whether the input color is a primary color or not
            //Colors color;
            //bool valid = Enum.TryParse(Console.ReadLine(), ignoreCase: true, out color);
            //if (valid)
            //{
            //    switch (color)
            //    {
            //        case Colors.Red:
            //        case Colors.Blue:
            //        case Colors.Green:
            //            Console.WriteLine("input color is a primary color");
            //            break;

            //    }
            //}
            //else
            //{
            //    Console.WriteLine("color is not primary color");
            //}


            #endregion


            #region Q6
            //Create a struct called "Point" to represent a 2D point with properties "X" and "Y". Write a C# program that takes two points as input from the user and calculates the distance between them.
            //Point p1 = new Point();
            //Point p2 = new Point();
            //Console.WriteLine("'Enter the First number in Point number 1 ");
            //p1.x = int.TryParse(Console.ReadLine(), out int x) ? x : 0;
            //Console.WriteLine("Enter the Second number in Point number 1 ");
            //p1.y = int.TryParse(Console.ReadLine(), out int y) ? y : 0;

            //Console.WriteLine("Enter the First number in Point number 2 ");
            //p2.x = int.TryParse(Console.ReadLine(), out int x2) ? x2 : 0;
            //Console.WriteLine("Enter the Second number in Point number 2 ");
            //p2.y = int.TryParse(Console.ReadLine(), out int y2) ? y2 : 0;

            //Console.Write("the distancec between this 2 points = ");
            //Calc_distance(p1, p2, out int dx, out int dy);
            //Console.WriteLine($"dx= {dx} , dy = {dy} ");
            #endregion

            #region Q7
            //Create a struct called "Person" with properties "Name" and "Age". Write a C# program that takes details of 3 persons as input from the user and displays the name and age of the oldest person.
            //Person p1 = new Person();
            //Person p2 = new Person();
            //Person p3 = new Person();
            //Console.WriteLine("enter the data about First Person");
            //p1.Name = Console.ReadLine()!;
            //p1.Age = int.TryParse(Console.ReadLine(), out int age1) ? age1 : 0;

            //Console.WriteLine("enter the data about Second Person");
            //p2.Name = Console.ReadLine()!;
            //p2.Age = int.TryParse(Console.ReadLine(), out int age2) ? age2 : 0;

            //Console.WriteLine("enter the data about Third Person");
            //p3.Name = Console.ReadLine()!;
            //p3.Age = int.TryParse(Console.ReadLine(), out int age3) ? age3 : 0;

            //Person oldest = p1;

            //if (p2.Age > oldest.Age)
            //    oldest = p2;

            //if (p3.Age > oldest.Age)
            //    oldest = p3;

            //Console.WriteLine($"The oldest person is {oldest.Name}, Age = {oldest.Age}");
            #endregion

            //  Part 02 :Encapsulation
            #region Test classes
            //Hiring_Date_Data hiring_Date_Data = new Hiring_Date_Data(1, 2, 2000);
            //SecurityLevel securityLevel = SecurityLevel.Developer;
            //Employee emp = new Employee(10, "Mohamed", securityLevel, 200000, hiring_Date_Data, 'm');

            //Console.WriteLine(hiring_Date_Data);//tostring

            //Console.WriteLine(emp);//tostring

            //emp.Gender = 's';//check gender prop
            //Console.WriteLine(emp.Gender);// not valid  
            #endregion

            #region Q6
            //Create an array of Employees with size three a DBA, Guest and the third one is security officer who have full permissions. (Employee [] EmpArr;)

            //Hiring_Date_Data hiring_Date_Data1 = new Hiring_Date_Data(1, 2, 2000);
            //Hiring_Date_Data hiring_Date_Data2 = new Hiring_Date_Data(16, 2, 2005);
            //Hiring_Date_Data hiring_Date_Data3 = new Hiring_Date_Data(12, 5, 2004);

            //Employee[] emp = new Employee[3];
            //{
            //    emp[0] = new Employee(10, "Mohamed", SecurityLevel.DBA, 20000, hiring_Date_Data1, 'm');
            //    emp[1] = new Employee(10, "Ahmed", SecurityLevel.Guest, 10000, hiring_Date_Data2, 'm');
            //    emp[2] = new Employee(10, "Mazen", SecurityLevel.SecurityOfficer, 30000, hiring_Date_Data3, 'm');

            //}
            //foreach (var item in emp)
            //{
            //    Console.WriteLine(item);
            //}
                #endregion
        }

    }
}

