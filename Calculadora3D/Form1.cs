namespace Calculadora3D
{
    public partial class Form1 : Form
    {
        private CalculadoraCostes calculadora;

        public Form1()
        {
            InitializeComponent();
            PonerIcono();
            calculadora = GestorConfiguracion.CargarConfiguracion();
            MostrarTarifas();
            LimpiarResultados();

            AcceptButton = btnCalcular; // Enter equivale a pulsar "Calcular"
            foreach (var campo in new[] { txtHoras, txtMinutos, txtGramos, txtCantidadPiezas })
            {
                campo.TextChanged += (_, _) => Calcular(mostrarErrores: false);
            }
        }

        public void ActualizarConfiguracion(CalculadoraCostes nuevaCalculadora)
        {
            calculadora = nuevaCalculadora;
            MostrarTarifas();
            Calcular(mostrarErrores: false);
        }

        // Icono de ALT-F4 Studio en la ventana y la barra de tareas.
        private void PonerIcono()
        {
            using var icono = typeof(Form1).Assembly.GetManifestResourceStream("logo.ico")!;
            Icon = new Icon(icono);
        }

        private void BtnCalcular_Click(object? sender, EventArgs e) => Calcular(mostrarErrores: true);

        // Mientras se escribe no se muestran avisos: un dato incompleto solo deja los importes a cero.
        private void Calcular(bool mostrarErrores)
        {
            try
            {
                decimal horas = 0;
                if (!string.IsNullOrWhiteSpace(txtHoras.Text) && !Numeros.TryLeer(txtHoras.Text, out horas))
                {
                    Rechazar("Por favor, ingresa un valor válido para las horas.", mostrarErrores);
                    return;
                }

                decimal minutos = 0;
                if (!string.IsNullOrWhiteSpace(txtMinutos.Text) && !Numeros.TryLeer(txtMinutos.Text, out minutos))
                {
                    Rechazar("Por favor, ingresa un valor válido para los minutos.", mostrarErrores);
                    return;
                }

                if (!Numeros.TryLeer(txtGramos.Text, out decimal gramos))
                {
                    // Sin gramos todavía, al escribir se muestra ya el coste del tiempo.
                    if (mostrarErrores || !string.IsNullOrWhiteSpace(txtGramos.Text))
                    {
                        Rechazar("Por favor, ingresa un valor válido para los gramos.", mostrarErrores);
                        return;
                    }
                }

                var resultado = calculadora.Calcular(horas + (minutos / 60m), gramos);

                lblAmortizacionTotal.Text = $"{resultado.CostoAmortizacion:F2} €";
                lblLuzTotal.Text = $"{resultado.CostoLuz:F2} €";
                lblMantenimientoTotal.Text = $"{resultado.CostoMantenimiento:F2} €";
                lblFilamentoTotal.Text = $"{resultado.CostoFilamento:F2} €";

                // Coste Total (bruto de toda la impresión)
                lblCostoTotal.Text = $"{resultado.CostoTotal:F2} €";

                var cultura = new System.Globalization.CultureInfo("es-ES");
                if (!int.TryParse(txtCantidadPiezas.Text, System.Globalization.NumberStyles.Number, cultura, out int cantidadPiezas) || cantidadPiezas <= 0)
                {
                    lblCostoPorPieza.Text = $"{0m:F2} €";
                    if (mostrarErrores)
                    {
                        MostrarAviso("Por favor, ingresa una cantidad válida de piezas (mayor a 0).");
                    }
                    return;
                }

                // Coste por Pieza (coste total dividido por cantidad de piezas)
                lblCostoPorPieza.Text = $"{resultado.CostoTotal / cantidadPiezas:F2} €";
            }
            catch (Exception ex)
            {
                // Por ejemplo, un número tan grande que desborda el cálculo.
                LimpiarResultados();
                if (mostrarErrores)
                {
                    MessageBox.Show($"Error al calcular: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Rechazar(string mensaje, bool mostrarErrores)
        {
            LimpiarResultados();
            if (mostrarErrores)
            {
                MostrarAviso(mensaje);
            }
        }

        private static void MostrarAviso(string mensaje) =>
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void MostrarTarifas()
        {
            lblAmortizacionValor.Text = $"({Numeros.FormatearTarifa(calculadora.AmortizacionPorHora)} €/h)";
            lblLuzValor.Text = $"({Numeros.FormatearTarifa(calculadora.LuzPorHora)} €/h)";
            lblMantenimientoValor.Text = $"({Numeros.FormatearTarifa(calculadora.MantenimientoPorHora)} €/h)";
            lblFilamentoValor.Text = $"({Numeros.FormatearTarifa(calculadora.FilamentoPorGramo)} €/g)";
        }

        // Deja los importes a cero para no mostrar resultados calculados con tarifas antiguas.
        private void LimpiarResultados()
        {
            string cero = $"{0m:F2} €";
            lblAmortizacionTotal.Text = cero;
            lblLuzTotal.Text = cero;
            lblMantenimientoTotal.Text = cero;
            lblFilamentoTotal.Text = cero;
            lblCostoTotal.Text = cero;
            lblCostoPorPieza.Text = cero;
        }
    }
}
