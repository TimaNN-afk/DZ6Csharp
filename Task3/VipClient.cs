using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task3
{
    internal class VipClient : IAnticafeClient, IConsolePrintable
    {
        public static int HourCost = 150;

        private string FullName {  get; set; }
        private int Hours { get; set; }
        string IAnticafeClient.FullName { get => FullName; set => FullName = value; }
        int IAnticafeClient.Hours { get => Hours; set => Hours = value; }

        public decimal TotalCost()
        {
            decimal baseCost = Hours * HourCost;
            decimal tax = baseCost * 0.05m;
            return baseCost + tax;
        }

        public void Print()
        {
            Console.WriteLine($"VIP клиент: {FullName}, Часов: {Hours}, Стоимость часа: {HourCost} руб., Итого с налогом 5%: {TotalCost()} руб.");
        }
    }
}
