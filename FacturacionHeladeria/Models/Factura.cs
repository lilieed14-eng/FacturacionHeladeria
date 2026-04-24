namespace FacturacionHeladeria.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public string NoFactura { get; set; }       // Ej: FAC-0001
        public string Cliente { get; set; }
        public string Telefono { get; set; }
        public DateTime Fecha { get; set; }
        public string UsuarioNombre { get; set; }   // quien facturó
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }       // monto fijo o %
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }       // Efectivo / Tarjeta / Transferencia
        public string Observaciones { get; set; }
        public int Estatus { get; set; }             // 1=Activa 0=Anulada

        public ICollection<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
    }
}
