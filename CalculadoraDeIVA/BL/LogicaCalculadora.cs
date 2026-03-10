using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class LogicaCalculadora
    {
        public decimal CalcularDebitoFiscal(decimal cf, decimal ret1, decimal ret2, decimal map)
        {
            // Sumamos todas las variables. Si Retenciones2 es 0, no afectará el resultado.
            return cf + ret1 + ret2 + map;
        }

        public decimal CalcularVentaTotal(decimal df)
        {
            // Fórmula solicitada: (DF / 0.21) * 1.21
            if (df == 0) return 0;
            return (df / 0.21m) * 1.21m;
        }

        public decimal CalcularDiferencia(decimal df, decimal cf)
        {
            return df - cf;
        }
    }
}
