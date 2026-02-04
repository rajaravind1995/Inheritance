using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    public class Manager : Employee
    {
        public void Manage()
        {
            Console.WriteLine("Manager is managing the team");
        }
    }
}
