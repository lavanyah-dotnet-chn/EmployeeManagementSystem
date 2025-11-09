using EmployeeManagementSystem;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Seed data
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 48000, Experience = 3 },
                new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 75000, Experience = 5 },
                new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 60000, Experience = 7 },
                new Employee { Id = 4, Name = "Diana", Department = "IT", Salary = 82000, Experience = 10 },
                new Employee { Id = 5, Name = "Ethan", Department = "Sales", Salary = 55000, Experience = 4 },
                new Employee { Id = 6, Name = "Fiona", Department = "Finance", Salary = 47000, Experience = 2 },
                new Employee { Id = 7, Name = "George", Department = "HR", Salary = 53000, Experience = 6 },
                new Employee { Id = 8, Name = "Hannah", Department = "IT", Salary = 95000, Experience = 12 },
                new Employee { Id = 9, Name = "Ian", Department = "Sales", Salary = 49000, Experience = 3 },
                new Employee { Id = 10, Name = "Julia", Department = "Finance", Salary = 72000, Experience = 9 }
            };

            // Step 2: Filter employees with salary > 50,000
            var highSalaryEmployees = employees
                .Where(e => e.Salary > 50000)
                .ToList();

            Console.WriteLine("=== Employees with Salary > 50,000 ===");
            foreach (var e in highSalaryEmployees)
            {
                Console.WriteLine($"{e.Name} - {e.Department} - ${e.Salary}");
            }

            Console.WriteLine("\n=== Employees Sorted by Experience (Descending) ===");
            var sortedByExperience = employees
                .OrderByDescending(e => e.Experience)
                .ToList();

            foreach (var e in sortedByExperience)
            {
                Console.WriteLine($"{e.Name} - {e.Experience} years");
            }

            Console.WriteLine("\n=== Group Employees by Department ===");
            var groupedByDepartment = employees
                .GroupBy(e => e.Department)
                .Select(g => new { Department = g.Key, Count = g.Count() });

            foreach (var group in groupedByDepartment)
            {
                Console.WriteLine($"{group.Department}: {group.Count} employees");
            }

            Console.WriteLine("\n=== Salary Analytics ===");
            var highestSalary = employees.Max(e => e.Salary);
            var lowestSalary = employees.Min(e => e.Salary);
            var averageSalary = employees.Average(e => e.Salary);

            Console.WriteLine($"Highest Salary: ${highestSalary}");
            Console.WriteLine($"Lowest Salary: ${lowestSalary}");
            Console.WriteLine($"Average Salary: ${Math.Round(averageSalary, 2)}");

            Console.WriteLine("\n=== Projection: Name and Department Only ===");
            var projectedEmployees = employees
                .Select(e => new { e.Name, e.Department });

            foreach (var e in projectedEmployees)
            {
                Console.WriteLine($"{e.Name} - {e.Department}");
            }

            Console.WriteLine("\n=== End of Report ===");
        }
    }
}