using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_MethodOverloadingExample3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            employee softwareengineer=new employee(10,"ravi");
            softwareengineer.calsal(100000, 20000);
            employee MANAGER = new employee(101, "KARAN");
            MANAGER.calsal(80000, 20000, 10000);
            employee DOCTOR = new employee(112, "AMAR");
            DOCTOR.calsal(100000, 20000, 10000, 5000);

        }
    }
}
