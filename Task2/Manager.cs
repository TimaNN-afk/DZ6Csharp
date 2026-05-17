using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task2
{
    internal class Manager : ISalary, IConsolePrintable
    {
        private string FullName { get; set; }
        string ISalary.FullName { get => FullName; set => FullName = value; }
        private int WorkDays { get; set; }
        int ISalary.WorkDays { get => WorkDays; set => WorkDays = value; }

        public double CalculateSalary()
        {
            return WorkDays * 1000;
        }

        public void Print()
        {
            Console.WriteLine($"Менеджер: {FullName}, Рабочих дней: {WorkDays}, Зарплата: {CalculateSalary():F2}");
        }
    }
}
