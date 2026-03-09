using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Insira um numero");
            num = int .Parse(Console.ReadLine());
            num = num * 2;
            Console.WriteLine("{0}",num);
        }
    }
}
