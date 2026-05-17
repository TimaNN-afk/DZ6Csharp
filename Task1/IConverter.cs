using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task1
{
    internal interface IConverter
    {
        string FromScale { get; set; }
        string ToScale { get; set; }
        double Convert( double value );
    }
}
