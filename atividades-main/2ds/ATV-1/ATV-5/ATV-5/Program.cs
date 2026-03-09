using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int celsius;
            int fahrenheit;
            Console.WriteLine("Digite a temperatura em celsius");
            celsius  = int.Parse(Console.ReadLine());
            fahrenheit = celsius * 9 / 5 + 32;
            Console.WriteLine("fahrenheit{0}", fahrenheit);
        }
    }
}
