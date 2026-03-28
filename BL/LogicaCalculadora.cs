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

        public int CalcularPuntoVenta(int valorPv, int diasMes)
        {
            // Fórmula: Valor + Mes - 1
            if (valorPv == 0 && diasMes == 0) return 0;
            return valorPv + diasMes - 1;
        }

        public void CalcularDivisionVenta(decimal ventaTotal, out decimal porcentajeMayor, out decimal resultadoMayor, out decimal porcentajeMenor, out decimal resultadoMenor)
        {
            if (ventaTotal <= 0)
            {
                porcentajeMayor = resultadoMayor = porcentajeMenor = resultadoMenor = 0;
                return;
            }

            // Generar aleatorio entre 60.01 y 64.99
            Random rnd = new Random();
            // Next(6001, 6500) nos da un entero entre 6001 y 6499, luego dividimos por 100
            decimal pMayor = rnd.Next(6001, 6500) / 100m;

            porcentajeMayor = pMayor;
            porcentajeMenor = 100m - pMayor;

            // Calculamos los montos (Porcentaje / 100 * Total)
            resultadoMayor = (porcentajeMayor / 100m) * ventaTotal;
            resultadoMenor = ventaTotal - resultadoMayor;
        }
    }
}
