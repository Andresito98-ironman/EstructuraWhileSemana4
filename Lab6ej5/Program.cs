using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6ej5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int trabajadores;
            double sueldo;
            double essalud;
            double cts;
            double tsueldo = 0;
            double tessalud = 0;
            double tcts = 0;    

            Console.Write("Registrar el numero de trabajadores: ");
            trabajadores = int.Parse(Console.ReadLine());   

            for (int i = 0; i < trabajadores; i++)
            {
                Console.Write("Registrar el sueldo del trabajor" + (i + 1) + " ");  
                sueldo = double.Parse(Console.ReadLine());
                essalud = sueldo * 0.1;
                cts = sueldo * 0.12;


                tsueldo += sueldo;
                tessalud += essalud;
                tcts += cts;
            }

            Console.WriteLine("El total de sueldos a pagar es : S/" + tsueldo + "soles");
            Console.WriteLine("El total de Essalud a pagar es : S/" + tessalud + "soles");
            Console.WriteLine("El total de CTS a pagar es : S/" + tcts + "Soles");


        }
    }
}
