namespace Calculadora3D
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            // Botón Configuración (arriba a la derecha)
            btnConfiguracion = new Button();
            btnConfiguracion.Text = "⚙ Configuración";
            btnConfiguracion.Location = new Point(600, 20);
            btnConfiguracion.Size = new Size(80, 30);
            btnConfiguracion.Font = new Font("Arial", 9);
            btnConfiguracion.BackColor = Color.FromArgb(158, 158, 158);
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Cursor = Cursors.Hand;
            btnConfiguracion.Click += BtnConfiguracion_Click;
            Controls.Add(btnConfiguracion);
            // Título principal
            Label lblTitulo = new Label();
            lblTitulo.Text = "Calculadora de Costes de Producción";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Size = new Size(400, 40);
            Controls.Add(lblTitulo);
            // Sección: Datos de la Pieza
            Label lblDatos = new Label();
            lblDatos.Text = "Datos de la Pieza";
            lblDatos.Font = new Font("Arial", 12, FontStyle.Bold);
            lblDatos.Location = new Point(20, 70);
            lblDatos.Size = new Size(200, 25);
            Controls.Add(lblDatos);
            // Tiempo de Impresión - Horas
            Label lblTiempo = new Label();
            lblTiempo.Text = "Tiempo de Impresión:";
            lblTiempo.Location = new Point(20, 100);
            lblTiempo.Size = new Size(140, 25);
            Controls.Add(lblTiempo);
            txtHoras = new TextBox();
            txtHoras.Location = new Point(160, 100);
            txtHoras.Size = new Size(50, 25);
            txtHoras.Text = "4";
            Controls.Add(txtHoras);
            Label lblH = new Label();
            lblH.Text = "h";
            lblH.Location = new Point(215, 100);
            lblH.Size = new Size(20, 25);
            Controls.Add(lblH);
            // Minutos
            txtMinutos = new TextBox();
            txtMinutos.Location = new Point(240, 100);
            txtMinutos.Size = new Size(50, 25);
            txtMinutos.Text = "09";
            Controls.Add(txtMinutos);
            Label lblMin = new Label();
            lblMin.Text = "min";
            lblMin.Location = new Point(295, 100);
            lblMin.Size = new Size(30, 25);
            Controls.Add(lblMin);
            // Filamento utilizado
            Label lblFilamento = new Label();
            lblFilamento.Text = "Filamento Utilizado (gramos):";
            lblFilamento.Location = new Point(400, 100);
            lblFilamento.Size = new Size(200, 25);
            Controls.Add(lblFilamento);
            txtGramos = new TextBox();
            txtGramos.Location = new Point(600, 100);
            txtGramos.Size = new Size(80, 25);
            txtGramos.Text = "31,42";
            Controls.Add(txtGramos);
            // Cantidad de Piezas
            Label lblCantidad = new Label();
            lblCantidad.Text = "Cantidad de Piezas:";
            lblCantidad.Location = new Point(20, 135);
            lblCantidad.Size = new Size(140, 25);
            Controls.Add(lblCantidad);
            txtCantidadPiezas = new TextBox();
            txtCantidadPiezas.Location = new Point(160, 135);
            txtCantidadPiezas.Size = new Size(50, 25);
            txtCantidadPiezas.Text = "1";
            Controls.Add(txtCantidadPiezas);
            // Botón Calcular
            btnCalcular = new Button();
            btnCalcular.Text = "Calcular Costo";
            btnCalcular.Location = new Point(20, 170);
            btnCalcular.Size = new Size(660, 40);
            btnCalcular.Font = new Font("Arial", 11, FontStyle.Bold);
            btnCalcular.BackColor = Color.FromArgb(63, 81, 181);
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Cursor = Cursors.Hand;
            btnCalcular.Click += BtnCalcular_Click;
            Controls.Add(btnCalcular);
            // Sección: Desglose de Costes
            Label lblDesglose = new Label();
            lblDesglose.Text = "Desglose de Costes";
            lblDesglose.Font = new Font("Arial", 12, FontStyle.Bold);
            lblDesglose.Location = new Point(20, 220);
            lblDesglose.Size = new Size(200, 25);
            Controls.Add(lblDesglose);
            // Amortización
            Label lblAmortizacionLabel = new Label();
            lblAmortizacionLabel.Text = "Amortización:";
            lblAmortizacionLabel.Location = new Point(20, 250);
            lblAmortizacionLabel.Size = new Size(150, 25);
            Controls.Add(lblAmortizacionLabel);
            lblAmortizacionValor = new Label();
            lblAmortizacionValor.Text = "(0.10 €/h)";
            lblAmortizacionValor.Location = new Point(180, 250);
            lblAmortizacionValor.Size = new Size(100, 25);
            Controls.Add(lblAmortizacionValor);
            lblAmortizacionTotal = new Label();
            lblAmortizacionTotal.Text = "0.00 €";
            lblAmortizacionTotal.Location = new Point(580, 250);
            lblAmortizacionTotal.Size = new Size(100, 25);
            lblAmortizacionTotal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(lblAmortizacionTotal);
            // Luz
            Label lblLuzLabel = new Label();
            lblLuzLabel.Text = "Luz (Energía):";
            lblLuzLabel.Location = new Point(20, 280);
            lblLuzLabel.Size = new Size(150, 25);
            Controls.Add(lblLuzLabel);
            lblLuzValor = new Label();
            lblLuzValor.Text = "(0.03 €/h)";
            lblLuzValor.Location = new Point(180, 280);
            lblLuzValor.Size = new Size(100, 25);
            Controls.Add(lblLuzValor);
            lblLuzTotal = new Label();
            lblLuzTotal.Text = "0.00 €";
            lblLuzTotal.Location = new Point(580, 280);
            lblLuzTotal.Size = new Size(100, 25);
            lblLuzTotal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(lblLuzTotal);
            // Mantenimiento
            Label lblMantenimientoLabel = new Label();
            lblMantenimientoLabel.Text = "Mantenimiento:";
            lblMantenimientoLabel.Location = new Point(20, 310);
            lblMantenimientoLabel.Size = new Size(150, 25);
            Controls.Add(lblMantenimientoLabel);
            lblMantenimientoValor = new Label();
            lblMantenimientoValor.Text = "(0.05 €/h)";
            lblMantenimientoValor.Location = new Point(180, 310);
            lblMantenimientoValor.Size = new Size(100, 25);
            Controls.Add(lblMantenimientoValor);
            lblMantenimientoTotal = new Label();
            lblMantenimientoTotal.Text = "0.00 €";
            lblMantenimientoTotal.Location = new Point(580, 310);
            lblMantenimientoTotal.Size = new Size(100, 25);
            lblMantenimientoTotal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(lblMantenimientoTotal);
            // Filamento
            Label lblFilamentoLabel = new Label();
            lblFilamentoLabel.Text = "Filamento:";
            lblFilamentoLabel.Location = new Point(20, 340);
            lblFilamentoLabel.Size = new Size(150, 25);
            Controls.Add(lblFilamentoLabel);
            lblFilamentoValor = new Label();
            lblFilamentoValor.Text = "(0.02 €/g)";
            lblFilamentoValor.Location = new Point(180, 340);
            lblFilamentoValor.Size = new Size(100, 25);
            Controls.Add(lblFilamentoValor);
            lblFilamentoTotal = new Label();
            lblFilamentoTotal.Text = "0.00 €";
            lblFilamentoTotal.Location = new Point(580, 340);
            lblFilamentoTotal.Size = new Size(100, 25);
            lblFilamentoTotal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(lblFilamentoTotal);
            // Línea separadora
            Label lblSeparador = new Label();
            lblSeparador.BorderStyle = BorderStyle.FixedSingle;
            lblSeparador.Location = new Point(20, 370);
            lblSeparador.Size = new Size(660, 1);
            Controls.Add(lblSeparador);
            // Coste Total
            Label lblCosteTotalLabel = new Label();
            lblCosteTotalLabel.Text = "Coste Total de Producción:";
            lblCosteTotalLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            lblCosteTotalLabel.Location = new Point(20, 380);
            lblCosteTotalLabel.Size = new Size(250, 25);
            Controls.Add(lblCosteTotalLabel);
            lblCostoTotal = new Label();
            lblCostoTotal.Text = "0.00 €";
            lblCostoTotal.Font = new Font("Arial", 18, FontStyle.Bold);
            lblCostoTotal.ForeColor = Color.FromArgb(63, 81, 181);
            lblCostoTotal.Location = new Point(50, 405);
            lblCostoTotal.Size = new Size(200, 35);
            Controls.Add(lblCostoTotal);
            // Coste por Pieza
            Label lblCostePorPiezaLabel = new Label();
            lblCostePorPiezaLabel.Text = "Coste por Pieza:";
            lblCostePorPiezaLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            lblCostePorPiezaLabel.Location = new Point(420, 380);
            lblCostePorPiezaLabel.Size = new Size(250, 25);
            Controls.Add(lblCostePorPiezaLabel);
            lblCostoPorPieza = new Label();
            lblCostoPorPieza.Text = "0.00 €";
            lblCostoPorPieza.Font = new Font("Arial", 18, FontStyle.Bold);
            lblCostoPorPieza.ForeColor = Color.FromArgb(76, 175, 80);
            lblCostoPorPieza.Location = new Point(450, 405);
            lblCostoPorPieza.Size = new Size(200, 35);
            Controls.Add(lblCostoPorPieza);
            // Configuración del formulario
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 450);
            Text = "Calculadora de Costes de Producción";
            Font = new Font("Arial", 10);
        }

        #endregion

        private TextBox txtHoras;
        private TextBox txtMinutos;
        private TextBox txtGramos;
        private TextBox txtCantidadPiezas;
        private Button btnCalcular;
        private Button btnConfiguracion;
        private Label lblAmortizacionValor;
        private Label lblAmortizacionTotal;
        private Label lblLuzValor;
        private Label lblLuzTotal;
        private Label lblMantenimientoValor;
        private Label lblMantenimientoTotal;
        private Label lblFilamentoValor;
        private Label lblFilamentoTotal;
        private Label lblCostoTotal;
        private Label lblCostoPorPieza;

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Usar cultura española para parsear números con coma
                var cultureInfo = new System.Globalization.CultureInfo("es-ES");

                if (!decimal.TryParse(txtHoras.Text, System.Globalization.NumberStyles.Number, cultureInfo, out decimal horas))
                {
                    MessageBox.Show("Por favor, ingresa un valor válido para las horas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtMinutos.Text, System.Globalization.NumberStyles.Number, cultureInfo, out decimal minutos))
                {
                    MessageBox.Show("Por favor, ingresa un valor válido para los minutos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtGramos.Text, System.Globalization.NumberStyles.Number, cultureInfo, out decimal gramos))
                {
                    MessageBox.Show("Por favor, ingresa un valor válido para los gramos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtCantidadPiezas.Text, System.Globalization.NumberStyles.Number, cultureInfo, out int cantidadPiezas) || cantidadPiezas <= 0)
                {
                    MessageBox.Show("Por favor, ingresa una cantidad válida de piezas (mayor a 0).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal horasTotales = horas + (minutos / 60m);

                var resultado = calculadora.Calcular(horasTotales, gramos);

                lblAmortizacionValor.Text = $"({calculadora.AmortizacionPorHora:F2} €/h)";
                lblAmortizacionTotal.Text = $"{resultado.CostoAmortizacion:F2} €";

                lblLuzValor.Text = $"({calculadora.LuzPorHora:F2} €/h)";
                lblLuzTotal.Text = $"{resultado.CostoLuz:F2} €";

                lblMantenimientoValor.Text = $"({calculadora.MantenimientoPorHora:F2} €/h)";
                lblMantenimientoTotal.Text = $"{resultado.CostoMantenimiento:F2} €";

                lblFilamentoValor.Text = $"({calculadora.FilamentoPorGramo:F2} €/g)";
                lblFilamentoTotal.Text = $"{resultado.CostoFilamento:F2} €";

                // Coste Total (bruto de toda la impresión)
                lblCostoTotal.Text = $"{resultado.CostoTotal:F2} €";

                // Coste por Pieza (coste total dividido por cantidad de piezas)
                decimal costoPorPieza = resultado.CostoTotal / cantidadPiezas;
                lblCostoPorPieza.Text = $"{costoPorPieza:F2} €";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnConfiguracion_Click(object sender, EventArgs e)
        {
            using (var formConfig = new FormConfiguracion(calculadora))
            {
                if (formConfig.ShowDialog(this) == DialogResult.OK)
                {
                    ActualizarConfiguracion(calculadora);
                    MessageBox.Show("Los cambios se han aplicado correctamente.", "Configuración Actualizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
