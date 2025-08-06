using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3_oop.Part_2_Q2
{
    internal interface IAuthenticationService
    {
        public bool AuthenticateUser(string Username,int Password);
        public bool AuthorizeUser(string Username,string role);
    }
}
