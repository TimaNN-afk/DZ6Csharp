using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task3
{
    internal class StandardClient : IAnticafeClient, IConsolePrintable
    {
        private string FullName {  get; set; }
        private int Hours {  get; set; }
        string IAnticafeClient.FullName { get => FullName; set => FullName = value; }
        int IAnticafeClient.Hours { get => Hours; set => Hours = value; }

        public decimal TotalCost()
        {
            return Hours * IAnticafeClient.HourCost;
        }

        public void Print()
        {
            Console.WriteLine($"Стандартный клиент: {FullName}, Часов: {Hours}, Стоимость часа: {IAnticafeClient.HourCost} руб., Итого: {TotalCost()} руб.");
        }
    }
}
