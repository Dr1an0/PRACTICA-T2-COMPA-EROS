using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARAMETROS_VALOR
{
    internal class Desarrollo
    {
        public static double TotalCompra() 
        {
            double monto, igv, total;

            Console.WriteLine("Ingres el monto a pagar: S/ ");
            monto = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"El IGV es: {monto * 0.18}");
            
            Console.WriteLine($"El monto total a pagar (con IGV) es: S/ {monto*igv} ");
            monto = Convert.ToDouble(Console.ReadLine());
            
            return monto

        }
    }
}
