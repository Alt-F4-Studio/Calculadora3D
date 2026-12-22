using System.Text.Json;

namespace Calculadora3D
{
    public class GestorConfiguracion
    {
        private static readonly string RutaConfiguracion = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Altf4-Studio", "Calculadora3D", "config.json");

        // Hasta ahora se guardaba junto al .exe; se lee de ahí si aún no existe en %AppData%.
        private static readonly string RutaAnterior = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public static CalculadoraCostes CargarConfiguracion()
        {
            try
            {
                bool migrar = !File.Exists(RutaConfiguracion);
                string ruta = migrar ? RutaAnterior : RutaConfiguracion;

                if (File.Exists(ruta))
                {
                    string json = File.ReadAllText(ruta);
                    var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var config = JsonSerializer.Deserialize<ConfiguracionJson>(json, opciones);

                    if (config != null)
                    {
                        var calculadora = new CalculadoraCostes
                        {
                            AmortizacionPorHora = (decimal)config.AmortizacionPorHora,
                            LuzPorHora = (decimal)config.LuzPorHora,
                            MantenimientoPorHora = (decimal)config.MantenimientoPorHora,
                            FilamentoPorGramo = (decimal)config.FilamentoPorGramo
                        };

                        if (migrar)
                        {
                            GuardarConfiguracion(calculadora);
                        }

                        return calculadora;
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
                Directory.CreateDirectory(Path.GetDirectoryName(RutaConfiguracion)!);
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
