namespace FacturacionHeladeria.Model
{
    public class Inventario
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public int Estatus { get; set; }
    }
}
