namespace Calculadora3D
{
    public partial class Form1 : Form
    {
        private CalculadoraCostes calculadora;

        public Form1()
        {
            InitializeComponent();
            calculadora = GestorConfiguracion.CargarConfiguracion();
        }

        public void ActualizarConfiguracion(CalculadoraCostes nuevaCalculadora)
        {
            calculadora = nuevaCalculadora;
        }
    }
}
