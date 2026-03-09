using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float num1;
            float num2;
            float num3;
            float media;
            Console.WriteLine("Insira uma nota:");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Insira outra nota:");
            num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Insira outra nota:");
            num3 = int.Parse(Console.ReadLine());
            media = (num1 + num2 + num3) / 3;
            if (media >= 7) 
            {
            }else{
                Console.WriteLine("Aprovado");
            }
            
        }
    }
}
