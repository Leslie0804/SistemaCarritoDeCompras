using System;

namespace SistemaCarritoCompras.WF
{
    public abstract class Producto : IPromocionable
    {
        // Propiedades autoimplementadas
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public double PrecioBase { get; set; }
        public double DescuentoPorCupon { get; set; }

        // Constructor parametrizado
        public Producto(string codigo, string descripcion, double precioBase)
        {
            Codigo = codigo;
            Descripcion = descripcion;
            PrecioBase = precioBase;
            DescuentoPorCupon = 0; // Por defecto
        }

        // Método abstracto para ser implementado por clases hijas
        public abstract double CalcularPrecioFinal();

        // Implementación de AplicarCupon (se dejará para que las hijas lo completen o se define aquí si es común)
        // El requerimiento pide que las hijas lo implementen, pero Producto implementa la interfaz.
        // Lo declaramos como virtual o dejamos que las hijas lo implementen si es necesario.
        // Según el requerimiento, la lógica de AplicarCupon es idéntica en ambas clases hijas.
        public virtual void AplicarCupon(string codigo)
        {
            if (codigo == "DESCUENTO20")
            {
                DescuentoPorCupon = PrecioBase * 0.20;
            }
        }

        // Sobreescritura del método ToString
        public override string ToString()
        {
            return $"[{Codigo}] {Descripcion} - Precio Base: ${PrecioBase:F2} - Final: ${CalcularPrecioFinal():F2}";
        }
    }
}
