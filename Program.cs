using System;
using System.Collections.Generic;

namespace CompanyManagement
{
    // Interface for employees who can create reports
    public interface IReportable
    {
        void CreateReport();
    }

    // Base Abstract Class
    public abstract class Employee
    {
        public string Name { get; set; }

        public Employee(string name)
        {
            Name = name;
        }

        // كل موظف يحسب مرتبه بطريقته
        public abstract double CalculateSalary();

        // Print method (Polymorphism)
        public virtual void Print()
        {
            Console.WriteLine($"Employee: {Name}");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }

    // FullTime Employee
    public class FullTime : Employee
    {
        public double Salary { get; set; }
        public double Overtime { get; set; }

        public FullTime(string name, double salary, double overtime)
            : base(name)
        {
            Salary = salary;
            Overtime = overtime;
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime;
        }
    }

    // PartTime Employee
    public class PartTime : Employee
    {
        public double HourRate { get; set; }
        public int Hours { get; set; }

        public PartTime(string name, double hourRate, int hours)
            : base(name)
        {
            HourRate = hourRate;
            Hours = hours;
        }

        public override double CalculateSalary()
        {
            return HourRate * Hours;
        }
    }

    // Manager (can create reports)
    public class Manager : Employee, IReportable
    {
        public double Salary { get; set; }
        public double Overtime { get; set; }
        public double Bonus { get; set; }

        public Manager(string name, double salary, double overtime, double bonus)
            : base(name)
        {
            Salary = salary;
            Overtime = overtime;
            Bonus = bonus;
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime + Bonus;
        }

        public void CreateReport()
        {
            Console.WriteLine($"Manager {Name} created a report.");
        }
    }

    // HR (can create reports)
    public class HR : Employee, IReportable
    {
        public double Salary { get; set; }
        public double Overtime { get; set; }

        public HR(string name, double salary, double overtime)
            : base(name)
        {
            Salary = salary;
            Overtime = overtime;
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime;
        }

        public void CreateReport()
        {
            Console.WriteLine($"HR {Name} created a report.");
        }
    }

    class Program
    {
        // Method that can print ANY employee (Polymorphism)
        static void PrintEmployee(Employee emp)
        {
            emp.Print();
            Console.WriteLine("----------------------");
        }

        static void Main(string[] args)
        {
            Employee e1 = new FullTime("Ahmed", 5000, 800);
            Employee e2 = new PartTime("Ali", 100, 40);
            Employee e3 = new Manager("Sara", 7000, 1000, 2000);
            Employee e4 = new HR("Mona", 4500, 600);

            // Print all employees
            PrintEmployee(e1);
            PrintEmployee(e2);
            PrintEmployee(e3);
            PrintEmployee(e4);

            // List of reports (Manager | HR)
            List<IReportable> reports = new List<IReportable>()
            {
                (IReportable)e3,
                (IReportable)e4
            };

            Console.WriteLine("Reports:");
            foreach (var r in reports)
            {
                r.CreateReport();
            }
        }
    }
}
