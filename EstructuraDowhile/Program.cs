using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraDowhile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int correlativo = 0;

            Console.WriteLine("La tabla del 10 es la siguiente: ");
            do
            {
                Console.WriteLine("10 X " + correlativo + " = " + (10 * correlativo));
                correlativo++;
            }
            while (correlativo <= 12);
            


        }
    }
}
