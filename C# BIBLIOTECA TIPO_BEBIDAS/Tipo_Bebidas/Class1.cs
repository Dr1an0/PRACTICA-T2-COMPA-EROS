using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tipo_Bebidas
{
    public class Class1
    {
        public static double Tipo_Bebidas(int Num_Bebidas)
        {
            int codigo;
            double PrecioB = 0, Precio;

            do
            {
                Console.WriteLine("\n**********************************************");
                Console.WriteLine("\n[1] Café Negro");
                Console.WriteLine("\n[2] Mocachino");
                Console.WriteLine("\n[3] Capuccino");
                Console.WriteLine("**********************************************\n");
                Console.Write("Ingrese el código de la bebida [1-3]: ");
                codigo = Convert.ToInt32(Console.ReadLine());

                switch (codigo)
                {
                    case 1:
                        Precio = 8.00;
                        break;
                    case 2:
                        Precio = 10.50;
                        break;
                    case 3:
                        Precio = 12.00;
                        break;
                    default:
                        Console.WriteLine("Error! Código no válido.");
                        Precio = 0;
                        break;
                }

            } while (codigo <= 0 || codigo > 3);
            PrecioB = Num_Bebidas * Precio;
            return PrecioB;

        }
    }
}
