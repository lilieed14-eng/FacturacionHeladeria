using FacturacionHeladeria.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FacturacionHeladeria.Pages
{
    public class ReportesModel : PageModel
    {

        private readonly AppDbContext _context;

        public ReportesModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)] public DateTime Desde { get; set; } = DateTime.Today.AddDays(-30);
        [BindProperty(SupportsGet = true)] public DateTime Hasta { get; set; } = DateTime.Today;

        public ResumenVentas Resumen { get; set; } = new();
        public List<FacturaResumen> Facturas { get; set; } = new();

        public async Task OnGetAsync()
        {
            var hasta = Hasta.Date.AddDays(1).AddTicks(-1); // incluir todo el día

            var facturas = await _context.Facturas
                .Include(f => f.Detalles)
                .Where(f => f.Fecha >= Desde.Date && f.Fecha <= hasta && f.Estatus == 1)
                .OrderByDescending(f => f.Fecha)
                .ToListAsync();

            Resumen = new ResumenVentas
            {
                TotalFacturas = facturas.Count,
                TotalVentas = facturas.Sum(f => f.Total),
                TotalDescuentos = facturas.Sum(f => f.Descuento),
                TotalSubtotal = facturas.Sum(f => f.Subtotal),
                PromedioVenta = facturas.Count > 0 ? facturas.Average(f => f.Total) : 0,
                VentaMaxima = facturas.Count > 0 ? facturas.Max(f => f.Total) : 0,
                ProductosMasVendidos = facturas
                    .SelectMany(f => f.Detalles)
                    .GroupBy(d => d.NombreProducto)
                    .Select(g => new ProductoVendido
                    {
                        Nombre = g.Key,
                        Cantidad = g.Sum(d => d.Cantidad),
                        Total = g.Sum(d => d.Subtotal)
                    })
                    .OrderByDescending(p => p.Cantidad)
                    .Take(5)
                    .ToList(),
                VentasPorMetodoPago = facturas
                    .GroupBy(f => f.MetodoPago)
                    .Select(g => new MetodoPagoResumen
                    {
                        Metodo = g.Key,
                        Cantidad = g.Count(),
                        Total = g.Sum(f => f.Total)
                    })
                    .OrderByDescending(m => m.Total)
                    .ToList()
            };

            Facturas = facturas.Select(f => new FacturaResumen
            {
                Id = f.Id,
                NoFactura = f.NoFactura,
                Cliente = f.Cliente,
                Fecha = f.Fecha,
                MetodoPago = f.MetodoPago,
                Total = f.Total,
                Descuento = f.Descuento,
                Cajero = f.UsuarioNombre,
                Productos = f.Detalles.Count
            }).ToList();
        }

        // ── DTOs ─────────────────────────────────────────────────────────
        public class ResumenVentas
        {
            public int TotalFacturas { get; set; }
            public decimal TotalVentas { get; set; }
            public decimal TotalSubtotal { get; set; }
            public decimal TotalDescuentos { get; set; }
            public decimal PromedioVenta { get; set; }
            public decimal VentaMaxima { get; set; }
            public List<ProductoVendido> ProductosMasVendidos { get; set; } = new();
            public List<MetodoPagoResumen> VentasPorMetodoPago { get; set; } = new();
        }

        public class ProductoVendido
        {
            public string Nombre { get; set; } = "";
            public int Cantidad { get; set; }
            public decimal Total { get; set; }
        }

        public class MetodoPagoResumen
        {
            public string Metodo { get; set; } = "";
            public int Cantidad { get; set; }
            public decimal Total { get; set; }
        }

        public class FacturaResumen
        {
            public int Id { get; set; }
            public string NoFactura { get; set; } = "";
            public string Cliente { get; set; } = "";
            public DateTime Fecha { get; set; }
            public string MetodoPago { get; set; } = "";
            public decimal Total { get; set; }
            public decimal Descuento { get; set; }
            public string Cajero { get; set; } = "";
            public int Productos { get; set; }
        }
    }
}
