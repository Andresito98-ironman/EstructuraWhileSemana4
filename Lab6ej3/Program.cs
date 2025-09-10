using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6ej3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidad; 
            int productos;
            int contador = 0;
             
            double TotalCompra = 0;
            double punidad;
            double igv;

            Console.Write("registrar los prodcutos que llevara: ");
            productos = int.Parse(Console.ReadLine());

            while (contador < productos)
            {
                Console.Write("Ingresar el precio del producto. "+ (contador + 1)+ " : ");
                punidad = Convert.ToDouble(Console.ReadLine());
                Console.Write("Registrar la cantidad de productos " +  (contador + 1) + " : ");
                cantidad = Convert.ToInt32(Console.ReadLine());


                TotalCompra += (punidad * cantidad);
                contador++;



            }
            igv = TotalCompra * 0.18;

            Console.WriteLine("El iGV de la compra es " + igv);
            Console.WriteLine("El total a pagar por tu compra es: "+TotalCompra + igv);






        }
    }
}
