using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6ej2
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            int diasTrabajados;
            int contador = 0;
            int horastrabajadas;
            int thoras = 0;
            double sueldo;
            double pagohora;


            Console.Write("Registrar cuantos dias de la semana trabajaste: ");
            diasTrabajados = Convert.ToInt32(Console.ReadLine());

            Console.Write("Registrar el pago por hora correspondiente: ");
            pagohora = Convert.ToDouble(Console.ReadLine());

            while (contador < diasTrabajados)

            {
                Console.Write("Registrar horas trabajadas para el dia " + (contador + 1) + " : ");
                horastrabajadas = Convert.ToInt32(Console.ReadLine());

                thoras += horastrabajadas;
                contador++;
            }
            Console.WriteLine("el sueldo del trabajdor es : " + (thoras * pagohora));

            


            
            
            
            
             
        }
    }
}
