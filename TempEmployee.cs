using System;
using System.Collections.Generic;
using System.Text;

namespace Salary_Calculator
{
    internal class TempEmployee: Employees
    {
        public decimal Salary = 1000;
        public override void CalculateSalary(int workingDays)
        {
            Console.WriteLine("Employee is Temp Type");
            Console.WriteLine("Salary is " + (workingDays * Salary).ToString("N2"));
        }
    }
}
