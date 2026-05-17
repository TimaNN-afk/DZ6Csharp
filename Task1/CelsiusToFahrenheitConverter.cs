using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task1
{
    internal class CelsiusToFahrenheitConverter : IConverter, IConsolePrintable
    {
        private string FromScale { get; set; }
        private string ToScale { get; set; }
        string IConverter.FromScale { get => FromScale; set => FromScale = value; }
        string IConverter.ToScale { get => ToScale; set => ToScale = value; }

        public CelsiusToFahrenheitConverter()
        {
            FromScale = "Цельсий";
            ToScale = "Фаренгейт";
        }


        public double Convert(double celsius)
        {
            return 1.8 * celsius + 32;
        }


        public void Print()
        {
            Console.WriteLine($"Конвертер: из {FromScale} в {ToScale}");
        }
    }
}
