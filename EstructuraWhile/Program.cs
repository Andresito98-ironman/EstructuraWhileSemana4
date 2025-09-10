using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraWhile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int correlativo = 0;


            Console.WriteLine("La tabla de multiplicar del 10 es: ");

            while (correlativo <= 12)
            {
                Console.WriteLine("10 X " + correlativo + " = " + (10 * correlativo));
                correlativo++;
            }


        }
    }
}
