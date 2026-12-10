using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace voiceSpend.Dominio.Formato
{
    public static class FormateadorMontos
    {
        private static readonly CultureInfo CulturaArgentina = CrearCulturaArgentina();

        private static CultureInfo CrearCulturaArgentina()
        {
            var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-AR").Clone();

            cultura.NumberFormat.CurrencyGroupSeparator = ".";
            cultura.NumberFormat.CurrencyDecimalSeparator = ",";

            cultura.NumberFormat.CurrencyPositivePattern = 2;
            cultura.NumberFormat.CurrencyNegativePattern = 12;

            return cultura;
        }

        public static string FormatearPesos(decimal monto)
        {
            return monto.ToString("C2", CulturaArgentina);
        }
    }
}
