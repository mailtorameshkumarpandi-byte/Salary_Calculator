using System;
using System.Collections.Generic;
using System.Text;

namespace Salary_Calculator
{
    internal class ContractEmployee : Employees
    {

        public decimal Salary = 50000;
        public override void CalculateSalary(int leaveDays)
        {
            Console.WriteLine("Employee is Contract Type");
            int monthOfDays = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
            DateTime firstMonthOfDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime endMonthOfDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, monthOfDays);
            int workingDays = 0;
            for (var date = firstMonthOfDay; date <= endMonthOfDay; date = date.AddDays(1))
            {
                if (!(date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday))
                {
                    workingDays++;
                }
            }
            decimal oneDaySalary = Salary / workingDays;
            decimal leaveSalary = oneDaySalary * leaveDays;
            Salary = Salary - leaveSalary;
            Console.WriteLine("Salary is " + Salary.ToString("N2"));
        }
    }
}
