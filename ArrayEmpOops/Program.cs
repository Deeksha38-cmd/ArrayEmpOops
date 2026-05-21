using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayEmpOops
{
    class Employee
    {
        int empid;
        string empname;
        double empsal;
        int percentage;
        public Employee(int empid,string empname, double empsal, int percentage)
        {
            this.empid = empid;
            this.empname = empname;
            this.empsal = empsal;
            this.percentage = percentage;
        }
        public void empDetails()
        {
            double empsaly = empsal * percentage / 100;
            empsal = empsaly + empsal;
            Console.WriteLine("Employee id is: " + empid);
            Console.WriteLine("Employee name is: " + empname);
            Console.WriteLine("Employee salary is: " + empsal);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number of employees ");
            int n = int.Parse(Console.ReadLine());
            Employee[] employee= new Employee[n];
            for(int i=0;i<n;i++)
            {
                Console.WriteLine("\n Enter Employee Details");
                Console.WriteLine("Enter Employee id ");
                int id = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Employee Name");
                string name = Console.ReadLine();
                Console.WriteLine("Enter Employee salary");
                double sal = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter Employee percentage");
                int percent = int.Parse(Console.ReadLine());
                employee[i] = new Employee(id, name, sal,percent);
            }
            Console.WriteLine("Student Details are");
            for (int i = 0; i < employee.Length; i++)
            {
                employee[i].empDetails();

            }
        }
        }
    }

