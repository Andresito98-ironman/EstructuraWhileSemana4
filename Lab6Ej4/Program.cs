using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Ej4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double personas;
            string genero;
            double hombres = 0;
            double mujeres = 0;
            int contador = 0;


            Console.Write("Ingrese la cantidad de personas que desea registrar: ");
            personas = Convert.ToDouble(Console.ReadLine());


            while (contador < personas)
            {
                Console.Write("Ingrese su genero de la persona (M/F) :");
                genero = Console.ReadLine();

                if (genero == "M")

                {
                    hombres++;
                }
                else if (genero == "F")

                { mujeres++; }

                else
                {
                    Console.WriteLine("Opcion no valida");
                    
                }
                contador++;
            }
            Console.WriteLine("la cantidad de hombres es : " + hombres + "Y el porcentaje es: " + (hombres / personas) * 100);
            Console.WriteLine("la cantidad de hombres es : " + mujeres + "Y el porcentaje es : " + (mujeres / personas) * 100);








        }
    }
}
