using Codigo_Limpio.Estructural;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class PagoAdapter : ITargetPagos
{
    private readonly PagoAntiguo _sistemaViejo;

    // Pasamos el sistema viejo por el constructor
    public PagoAdapter(PagoAntiguo sistemaViejo)
    {
        _sistemaViejo = sistemaViejo;
    }

    public void ProcesarPago(string cliente, string monto)
    {
        if (double.TryParse(monto, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double montoOk))
        {
            _sistemaViejo.RealizarPagoViejo(cliente, montoOk);
        }
        else
        {
            Console.WriteLine("Error: El monto no tiene un formato válido.");
        }
    }
}
