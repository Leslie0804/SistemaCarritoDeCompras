namespace SistemaCarritoCompras.WF
{
    public class ProductoPerecedero : Producto
    {
        public int DiasParaCaducar { get; set; }

        public ProductoPerecedero(string codigo, string descripcion, double precioBase, int diasParaCaducar)
            : base(codigo, descripcion, precioBase)
        {
            DiasParaCaducar = diasParaCaducar;
        }

        public override double CalcularPrecioFinal()
        {
            double precioConDescuentoTemporal = PrecioBase;

            // Si faltan 3 días o menos, 20% de descuento automático
            if (DiasParaCaducar <= 3)
            {
                precioConDescuentoTemporal = PrecioBase * 0.80;
            }

            return precioConDescuentoTemporal - DescuentoPorCupon;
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
