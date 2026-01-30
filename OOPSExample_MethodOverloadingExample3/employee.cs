using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_MethodOverloadingExample3
{
    internal class employee
    {
        int empno;
        string empname;
        double Basic, Hra, Da, Ta, GrossSal;
        public employee(int empno, string empname)
        {
            this.empno = empno;
            this.empname = empname;
        }
        internal void calsal(double Basic, double Hra)
        {
            GrossSal = Basic + Hra;
            Console.WriteLine("Empno is: " + this.empno + "  " + "Emp name is: " + this.empname + "  " +
            "grosssal is: " + this.GrossSal);
        }
        internal void calsal(double Basic, double Hra, double Da)
        {
            this.GrossSal = Basic + Hra + Da;
            Console.WriteLine("Empno is: " + this.empno + "  " + "Emp name is: " + this.empname + "  " +
            "grosssal is: " + this.GrossSal);
        }
        internal void calsal(double Basic, double Hra, double Da, double Ta)
        {
            this.GrossSal = Basic + Hra + Da + Ta;
            Console.WriteLine("Empno is: " + this.empno + "  " + "Emp name is: " + this.empname + "  " +
            "grosssal is: " + this.GrossSal);
        }
    }
}