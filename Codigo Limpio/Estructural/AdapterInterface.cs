using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio.Estructural
{
    public interface ITargetPagos
    {
        void ProcesarPago(string cliente, string monto);
    }
}
