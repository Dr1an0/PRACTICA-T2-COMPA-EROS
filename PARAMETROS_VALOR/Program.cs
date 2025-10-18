using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARAMETROS_VALOR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double Total_Pagar;

            Console.WriteLine("Ingrese el monto total a pagar: S/");

            Total_Pagar = Desarrollo.TotalCompra();

            Console.WriteLine("El monto total a pagar que ingreso es " + Total_Pagar);

        }
    }
}
