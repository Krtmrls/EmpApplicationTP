using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    public class PartTimeEmployee : IEmployee
    {
        public string Name { get; set; }
        public double RatePerHour { get; set; }
        public double HoursWorked { get; set; }

        public double ComputeSalary()
        {
            return RatePerHour * HoursWorked;
        }

        public void DisplayEmployee()
        {
            Console.WriteLine($"Employee: {Name}");
            Console.WriteLine($"Rate per Hour: {RatePerHour}");
            Console.WriteLine($"Hours Worked: {HoursWorked}");
            Console.WriteLine($"Basic Salary: {ComputeSalary()}");

        }
    }
}
