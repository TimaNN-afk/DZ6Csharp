using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Csharp.Task1
{
    internal class CelsiusToKelvinConverter  : IConverter, IConsolePrintable
    {
        private string FromScale { get; set; }
        private string ToScale { get; set; }
        string IConverter.FromScale { get => FromScale; set => FromScale = value; }
        string IConverter.ToScale { get => ToScale; set => ToScale = value; }

        public CelsiusToKelvinConverter()
        {
            FromScale = "Цельсий";
            ToScale = "Кельвин";
        }

        public double Convert(double celsius)
        {
            return celsius + 273.15;
        }

        public void Print()
        {
            Console.WriteLine($"Конвертер: из {FromScale} в {ToScale}");
        }
    }
}
