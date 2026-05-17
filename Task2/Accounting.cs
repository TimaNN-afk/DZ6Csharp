using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task2
{
    internal static class Accounting
    {
        public static double CalculateIncomeTax(ISalary employee, int days)
        {
            employee.WorkDays = days;
            double salary = employee.CalculateSalary();
            return salary * 0.13;
        }
    }
}
