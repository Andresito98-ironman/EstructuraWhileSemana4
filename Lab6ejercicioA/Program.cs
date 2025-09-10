using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6ejercicioA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad;
            double peso;
            int personas;
            int contador = 0;
            int tedad = 0;
            double tpeso = 0;

            Console.Write("Registrar cuantas personas ingresaran : ");
            personas = int.Parse(Console.ReadLine());

            while (contador < personas)
            {
                Console.Write("Registrar la edad de la persona "+(contador + 1) +" :");
                edad = int.Parse(Console.ReadLine());
                tedad = tedad + edad;

                Console.Write("Registrar el peso de la persona " + (contador + 1) + " :");
                peso = double.Parse(Console.ReadLine());

                tpeso += peso;


                contador++;

            }
            Console.WriteLine("El promedio de edad es : "+(tedad/personas));
            Console.WriteLine("El promedio de peso es : " +(Math.Round(tpeso/personas, 1)));


        }
    }
}
