using System.Globalization;

namespace Calculadora3D
{
    internal static class Numeros
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-ES");

        // Acepta coma o punto como separador decimal. No admite separador de miles,
        // para que "31.42" nunca se interprete como 3142.
        public static bool TryLeer(string texto, out decimal valor)
        {
            const NumberStyles estilo = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
                                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

            return decimal.TryParse(texto.Replace('.', ','), estilo, Cultura, out valor);
        }

        // Muestra al menos 2 decimales y conserva los que haya de más (0,018).
        public static string FormatearTarifa(decimal valor) => valor.ToString("0.00######", Cultura);
    }
}
