using System;
using System.Collections.Generic;
using System.Text;

namespace Salary_Calculator
{
    internal class PermanentEmployee: Employees
    {

        public decimal Salary = 100000;
        public override void CalculateSalary(int leaveDays)
        {
            Console.WriteLine("Employee is Permanent Type");
            int monthOfDays = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
            decimal oneDaySalary = Salary / monthOfDays;
            decimal leaveSalary = oneDaySalary * leaveDays;
            Salary = Salary - leaveSalary;
            Console.WriteLine("Salary is " + Salary.ToString("N2"));
        }
    }
}
