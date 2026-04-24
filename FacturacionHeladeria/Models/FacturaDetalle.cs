using FacturacionHeladeria.Model;

namespace FacturacionHeladeria.Models
{
    public class FacturaDetalle
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public Factura Factura { get; set; }
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }
        public string NombreProducto { get; set; }  // snapshot al momento de facturar
        public decimal PrecioUnitario { get; set; } // snapshot
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }        // Cantidad * PrecioUnitario
    }
}
