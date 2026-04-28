using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio.Estructural
{
    // Clase antigua con lógica de pagos legacy
    public class PagoAntiguo
    {
        public void RealizarPagoViejo(string cliente, double monto)
        {
            Console.WriteLine($"[Sistema Antiguo] Procesando pago de ${monto} para el cliente: {cliente}");
        }
    }
}
