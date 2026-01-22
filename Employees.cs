using System;
using System.Collections.Generic;
using System.Text;

namespace Salary_Calculator
{
    public abstract class Employees
    {
        public string Name { get; set; }
        public bool isEmployee { get; set; }
        public string Email { get; set; }
        public DateTime JoiningDate { get; set; }
        public void Display()
        {
            Console.WriteLine(Name + " Email:" + Email + " Current Employee:" + isEmployee);
        }
        public abstract void CalculateSalary(int days);
    }
}
