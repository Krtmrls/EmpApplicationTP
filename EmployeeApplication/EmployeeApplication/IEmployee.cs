using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    public interface IEmployee
    {
        string Name { get; set; }
        double RatePerHour { get; set; }
        double HoursWorked { get; set; }

        double ComputeSalary();
        void DisplayEmployee();
    }
}


