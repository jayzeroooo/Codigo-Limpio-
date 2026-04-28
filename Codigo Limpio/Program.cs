using Codigo_Limpio.Estructural;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE PAGOS (ADAPTER) ===");

            // 1. Configuramos el adaptador
            PagoAntiguo sistemaViejo = new PagoAntiguo();
            ITargetPagos procesador = new PagoAdapter(sistemaViejo);

            // 2. Pedimos los datos al usuario por consola
            Console.Write("Ingrese el nombre del cliente: ");
            string cliente = Console.ReadLine();

            Console.Write("Ingrese el monto a pagar: ");
            string monto = Console.ReadLine();

            // 3. El adaptador se encarga de procesar lo que el usuario escribió
            Console.WriteLine("\nEnviando datos al adaptador...");
            procesador.ProcesarPago(cliente, monto);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}