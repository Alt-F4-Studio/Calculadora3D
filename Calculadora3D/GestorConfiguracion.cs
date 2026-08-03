using System.Text.Json;

namespace Calculadora3D
{
    public class GestorConfiguracion
    {
        private static readonly string RutaConfiguracion = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public static CalculadoraCostes CargarConfiguracion()
        {
            try
            {
                if (File.Exists(RutaConfiguracion))
                {
                    string json = File.ReadAllText(RutaConfiguracion);
                    var opciones = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    var config = JsonSerializer.Deserialize<ConfiguracionJson>(json, opciones);

                    if (config != null)
                    {
                        return new CalculadoraCostes
                        {
                            AmortizacionPorHora = (decimal)config.AmortizacionPorHora,
                            LuzPorHora = (decimal)config.LuzPorHora,
                            MantenimientoPorHora = (decimal)config.MantenimientoPorHora,
                            FilamentoPorGramo = (decimal)config.FilamentoPorGramo
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la configuración: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return new CalculadoraCostes();
        }

        public static void GuardarConfiguracion(CalculadoraCostes calculadora)
        {
            try
            {
                var config = new ConfiguracionJson
                {
                    AmortizacionPorHora = (double)calculadora.AmortizacionPorHora,
                    LuzPorHora = (double)calculadora.LuzPorHora,
                    MantenimientoPorHora = (double)calculadora.MantenimientoPorHora,
                    FilamentoPorGramo = (double)calculadora.FilamentoPorGramo
                };

                var opciones = new JsonSerializerOptions 
                { 
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(config, opciones);
                File.WriteAllText(RutaConfiguracion, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la configuración: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class ConfiguracionJson
        {
            public double AmortizacionPorHora { get; set; }
            public double LuzPorHora { get; set; }
            public double MantenimientoPorHora { get; set; }
            public double FilamentoPorGramo { get; set; }
        }
    }
}
