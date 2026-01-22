using Salary_Calculator;
using System;
internal class Program
{
    static void Main(string[] args)
    {
        bool isContinue = true;
        try
        {
            do
            {
                Console.WriteLine("Welcome to Salary calculator!");
                Console.WriteLine("Which Salary type want to Proceed? 1.Permanent, 2.Contract, 3.Temp");
                int typeInput = Convert.ToInt32(Console.ReadLine());
                Program program = new Program();
                Employees employees = program.CreateObjectEmployee(typeInput);
                Console.WriteLine("Please enter your name");
                employees.Name = Console.ReadLine();
                Console.WriteLine("Please enter your email");
                employees.Email = Console.ReadLine();
                Console.WriteLine(@"Please enter employee joining date ""YYYY/MM/DD"" format");
                employees.JoiningDate = Convert.ToDateTime(Console.ReadLine());
                Console.WriteLine("Is he current employee? 1.Yes,2. No!");
                int employeeInt = Convert.ToInt32(Console.ReadLine());
                if (employeeInt == 1)
                {
                    employees.isEmployee = true;
                }
                else
                {
                    employees.isEmployee = false;
                }
                if (employees is TempEmployee)
                {
                    Console.WriteLine("Please enter Working days!");
                }
                else
                {
                    Console.WriteLine("Please enter leave days!");
                }
                int day = Convert.ToInt32(Console.ReadLine());
                employees.Display();
                employees.CalculateSalary(day);

                Console.WriteLine("Do you wanna exit, Press Y");
                string exit = Console.ReadLine();
                if (exit.ToUpper() == "Y")
                {
                    isContinue = false;
                }
                else
                {
                    Console.Clear();
                }
            } while (isContinue);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Happy program!");
        }
    }
        public Employees CreateObjectEmployee(int n)
        {
        if (n == 1)
        {
            Employees employees = new PermanentEmployee();
            return employees;
        }
        else if (n == 2)
        {
            Employees employees = new ContractEmployee();
            return employees;
        }
        else if (n == 3)
        {
            Employees employees = new TempEmployee();
            return employees;
        }
        else
        {
            return null;
        }
    }
}
