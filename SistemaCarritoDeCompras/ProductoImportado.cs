namespace SistemaCarritoCompras.WF
{
    public class ProductoImportado : Producto
    {
        public double TasaAduana { get; set; }

        public ProductoImportado(string codigo, string descripcion, double precioBase, double tasaAduana)
            : base(codigo, descripcion, precioBase)
        {
            TasaAduana = tasaAduana;
        }

        public override double CalcularPrecioFinal()
        {
            double precioConImpuesto = PrecioBase + (PrecioBase * TasaAduana);
            return precioConImpuesto - DescuentoPorCupon;
        }

        public override void AplicarCupon(string codigo)
        {
            if (codigo == "DESCUENTO20")
            {
                DescuentoPorCupon = PrecioBase * 0.20;
            }
        }
    }
}
