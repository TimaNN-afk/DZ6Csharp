using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task2
{
    internal interface ISalary
    {
        string FullName { get; set; }
        int WorkDays { get; set; }
        double CalculateSalary();
    }
}
