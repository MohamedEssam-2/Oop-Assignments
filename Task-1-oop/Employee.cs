using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Task_1_oop.Program;

namespace Task_1_oop
{
    internal class Employee
    {
        //Design and implement a Class for the employees in a company:
        //Employee is identified by an ID, Name, security level, salary, hire date and Gender.

        private int Id { get; set; }
         private string?Name { get; set; }
        private SecurityLevel securityLevel;
        private int salary { get; set; }
        private Hiring_Date_Data ?hiredate { get; set; }

        private char gender { get; set; }
        public Employee(int _id, string _name, SecurityLevel _securitylevel, int _salary, Hiring_Date_Data _hiredate, char gender)
        {
            Id = _id;
            Name = _name;
            securityLevel = _securitylevel;
            salary = _salary;
            hiredate = _hiredate;
            Gender = gender;
        }
        //We need to restrict the Gender field to be only M or F [Male or Female] 
        public char Gender
            {
            get { return gender;  }
            set
            {
               
                if (value == 'm' || value == 'f' || value == 'M' || value == 'F')
                {
                    gender = value;
                }
                else
                {
                    Console.WriteLine("invalid input in gender");
                    gender = 'U'; // default value
                }
              
            }

            }

        
        public override string ToString()
        {
           
            return $"ID: {Id}, Name: {Name}  , Security Level: {securityLevel}    , Salary: {salary}$  , Hire Date: {hiredate}  , Gender: {gender}";
        }
    }
}
