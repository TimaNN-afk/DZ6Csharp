using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task3
{
    internal interface IAnticafeClient
    {
        static int HourCost = 100;
        string FullName { get; set; }
        int Hours { get; set; }

        decimal TotalCost();
    }
}
