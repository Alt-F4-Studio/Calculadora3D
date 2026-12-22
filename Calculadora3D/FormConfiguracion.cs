namespace Calculadora3D
{
    public partial class FormConfiguracion : Form
    {
        private CalculadoraCostes calculadora;

        public FormConfiguracion(CalculadoraCostes calculadoraActual)
        {
            InitializeComponent();
            this.calculadora = calculadoraActual;
            CargarValores();
        }

        private void CargarValores()
        {
            txtAmortizacion.Text = Numeros.FormatearTarifa(calculadora.AmortizacionPorHora);
            txtLuz.Text = Numeros.FormatearTarifa(calculadora.LuzPorHora);
            txtMantenimiento.Text = Numeros.FormatearTarifa(calculadora.MantenimientoPorHora);
            txtFilamento.Text = Numeros.FormatearTarifa(calculadora.FilamentoPorGramo);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                Numeros.TryLeer(txtAmortizacion.Text, out decimal amortizacionPorHora);
                Numeros.TryLeer(txtLuz.Text, out decimal luzPorHora);
                Numeros.TryLeer(txtMantenimiento.Text, out decimal mantenimientoPorHora);
                Numeros.TryLeer(txtFilamento.Text, out decimal filamentoPorGramo);

                calculadora.AmortizacionPorHora = amortizacionPorHora;
                calculadora.LuzPorHora = luzPorHora;
                calculadora.MantenimientoPorHora = mantenimientoPorHora;
                calculadora.FilamentoPorGramo = filamentoPorGramo;

                GestorConfiguracion.GuardarConfiguracion(calculadora);
                MessageBox.Show("Configuración guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidarCampos()
        {
            if (!Numeros.TryLeer(txtAmortizacion.Text, out _))
            {
                MessageBox.Show("El valor de Amortización no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmortizacion.Focus();
                return false;
            }

            if (!Numeros.TryLeer(txtLuz.Text, out _))
            {
                MessageBox.Show("El valor de Luz no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuz.Focus();
                return false;
            }

            if (!Numeros.TryLeer(txtMantenimiento.Text, out _))
            {
                MessageBox.Show("El valor de Mantenimiento no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMantenimiento.Focus();
                return false;
            }

            if (!Numeros.TryLeer(txtFilamento.Text, out _))
            {
                MessageBox.Show("El valor de Filamento no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFilamento.Focus();
                return false;
            }

            return true;
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "Configuración de Costes";
            lblTitulo.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Size = new Size(300, 30);
            Controls.Add(lblTitulo);

            // Amortización
            Label lblAmortizacion = new Label();
            lblAmortizacion.Text = "Amortización (€/hora):";
            lblAmortizacion.Location = new Point(20, 70);
            lblAmortizacion.Size = new Size(150, 25);
            Controls.Add(lblAmortizacion);

            txtAmortizacion = new TextBox();
            txtAmortizacion.Location = new Point(180, 70);
            txtAmortizacion.Size = new Size(100, 25);
            Controls.Add(txtAmortizacion);

            // Luz
            Label lblLuz = new Label();
            lblLuz.Text = "Luz (€/hora):";
            lblLuz.Location = new Point(20, 105);
            lblLuz.Size = new Size(150, 25);
            Controls.Add(lblLuz);

            txtLuz = new TextBox();
            txtLuz.Location = new Point(180, 105);
            txtLuz.Size = new Size(100, 25);
            Controls.Add(txtLuz);

            // Mantenimiento
            Label lblMantenimiento = new Label();
            lblMantenimiento.Text = "Mantenimiento (€/hora):";
            lblMantenimiento.Location = new Point(20, 140);
            lblMantenimiento.Size = new Size(150, 25);
            Controls.Add(lblMantenimiento);

            txtMantenimiento = new TextBox();
            txtMantenimiento.Location = new Point(180, 140);
            txtMantenimiento.Size = new Size(100, 25);
            Controls.Add(txtMantenimiento);

            // Filamento
            Label lblFilamento = new Label();
            lblFilamento.Text = "Filamento (€/gramo):";
            lblFilamento.Location = new Point(20, 175);
            lblFilamento.Size = new Size(150, 25);
            Controls.Add(lblFilamento);

            txtFilamento = new TextBox();
            txtFilamento.Location = new Point(180, 175);
            txtFilamento.Size = new Size(100, 25);
            Controls.Add(txtFilamento);

            // Botón Guardar
            btnGuardar = new Button();
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(100, 220);
            btnGuardar.Size = new Size(80, 35);
            btnGuardar.BackColor = Color.FromArgb(76, 175, 80);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            Controls.Add(btnGuardar);

            // Botón Cancelar
            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(190, 220);
            btnCancelar.Size = new Size(80, 35);
            btnCancelar.BackColor = Color.FromArgb(244, 67, 54);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += BtnCancelar_Click;
            Controls.Add(btnCancelar);

            // Configuración del formulario
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 280);
            Text = "Configuración de Costes";
            Font = new Font("Arial", 10);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        #region Designer Variables
        private System.ComponentModel.IContainer components = null;
        private TextBox txtAmortizacion;
        private TextBox txtLuz;
        private TextBox txtMantenimiento;
        private TextBox txtFilamento;
        private Button btnGuardar;
        private Button btnCancelar;
        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
