using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3_oop.Part_2_Q2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        public string? username = "admin";
        public int password = 1234;
        string? role = "Administrator";
        public bool AuthenticateUser(string Username, int Password)
        {
            if (Username == this.username && Password == this.password)
            {
                Console.WriteLine("User authenticated successfully.");
                return true;
            }
            else
            {
                Console.WriteLine("Authentication failed. Invalid username or password.");
                return false;
            }
        }

        public bool AuthorizeUser(string Username, string role)
        {
            if (Username == this.username && role == this.role)
            {
                Console.WriteLine("User is authorized.");
                return true;
            }
            else
            {
                Console.WriteLine("Authorization failed. User does not have the required role.");
                return false;
            }
        }






    }
}
