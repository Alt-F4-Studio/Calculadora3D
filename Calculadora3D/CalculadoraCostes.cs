namespace Calculadora3D
{
    public class CalculadoraCostes
    {
        public decimal AmortizacionPorHora { get; set; } = 0.10m;
        public decimal LuzPorHora { get; set; } = 0.03m;
        public decimal MantenimientoPorHora { get; set; } = 0.05m;
        public decimal FilamentoPorGramo { get; set; } = 0.02m;

        public class ResultadoCostes
        {
            public decimal CostoAmortizacion { get; set; }
            public decimal CostoLuz { get; set; }
            public decimal CostoMantenimiento { get; set; }
            public decimal CostoFilamento { get; set; }
            public decimal CostoTotal { get; set; }
        }

        public ResultadoCostes Calcular(decimal horas, decimal gramos)
        {
            var resultado = new ResultadoCostes
            {
                CostoAmortizacion = horas * AmortizacionPorHora,
                CostoLuz = horas * LuzPorHora,
                CostoMantenimiento = horas * MantenimientoPorHora,
                CostoFilamento = gramos * FilamentoPorGramo
            };

            resultado.CostoTotal = resultado.CostoAmortizacion + 
                                   resultado.CostoLuz + 
                                   resultado.CostoMantenimiento + 
                                   resultado.CostoFilamento;

            return resultado;
        }
    }
}
