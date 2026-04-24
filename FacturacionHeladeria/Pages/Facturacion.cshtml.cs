using FacturacionHeladeria.Model;
using FacturacionHeladeria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace FacturacionHeladeria.Pages
{
    public class FacturacionModel : PageModel
    {
        private readonly AppDbContext _context;

        public FacturacionModel(AppDbContext context)
        {
            _context = context;
        }

        // ── Datos para el formulario ──────────────────────────────────────
        public List<Producto> Productos { get; set; } = new();
        public string MensajeExito { get; set; } = "";
        public int FacturaGuardadaId { get; set; } = 0;

        // ── Datos que llegan del POST ─────────────────────────────────────
        [BindProperty] public string Cliente { get; set; } = "";
        [BindProperty] public string Telefono { get; set; } = "";
        [BindProperty] public string MetodoPago { get; set; } = "Efectivo";
        [BindProperty] public decimal Descuento { get; set; } = 0;
        [BindProperty] public string Observaciones { get; set; } = "";
        [BindProperty] public string DetallesJson { get; set; } = "[]"; 
        // JSON de la tabla

        public async Task OnGetAsync()
        {
            Productos = await _context.Productos
                .Where(p => p.Estatus == 1)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Productos = await _context.Productos
                .Where(p => p.Estatus == 1)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            // Deserializar detalles desde JSON
            var detalles = JsonSerializer.Deserialize<List<DetalleInput>>(DetallesJson)
                           ?? new List<DetalleInput>();

            if (!detalles.Any())
            {
                ModelState.AddModelError("", "Debe agregar al menos un producto.");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Cliente))
            {
                ModelState.AddModelError("", "El nombre del cliente es obligatorio.");
                return Page();
            }

            // Generar número de factura
            int correlativo = await _context.Facturas.CountAsync() + 1;
            string noFactura = $"FAC-{correlativo:D4}";

            decimal subtotal = detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            decimal total = subtotal - Descuento;

            var factura = new Factura
            {
                NoFactura = noFactura,
                Cliente = Cliente.Trim(),
                Telefono = Telefono?.Trim() ?? "",
                Fecha = DateTime.Now,
                UsuarioNombre = HttpContext.Session.GetString("NombreCompleto") ?? "Sistema",
                Subtotal = subtotal,
                Descuento = Descuento,
                Total = total < 0 ? 0 : total,
                MetodoPago = MetodoPago,
                Observaciones = Observaciones?.Trim() ?? "",
                Estatus = 1,
                Detalles = detalles.Select(d => new FacturaDetalle
                {
                    ProductoId = d.ProductoId,
                    NombreProducto = d.Nombre,
                    PrecioUnitario = d.PrecioUnitario,
                    Cantidad = d.Cantidad,
                    Subtotal = d.Cantidad * d.PrecioUnitario
                }).ToList()
            };

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            // Descontar stock
            foreach (var det in factura.Detalles)
            {
                var inv = await _context.Inventarios
                    .FirstOrDefaultAsync(i => i.ProductoId == det.ProductoId && i.Estatus == 1);
                if (inv != null)
                {
                    inv.Stock -= det.Cantidad;
                    if (inv.Stock < 0) inv.Stock = 0;
                }
            }
            await _context.SaveChangesAsync();

            return RedirectToPage("/Facturacion", new { id = factura.Id, ok = 1 });
        }

        // ── Handler de impresión: devuelve los datos de una factura ───────
        public async Task<IActionResult> OnGetImprimirAsync(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura is null) return NotFound();

            // DTO plano, sin referencias circulares
            var dto = new
            {
                factura.NoFactura,
                factura.Cliente,
                factura.Telefono,
                factura.Fecha,
                factura.UsuarioNombre,
                factura.Subtotal,
                factura.Descuento,
                factura.Total,
                factura.MetodoPago,
                factura.Observaciones,
                Detalles = factura.Detalles.Select(d => new
                {
                    d.NombreProducto,
                    d.Cantidad,
                    d.PrecioUnitario,
                    d.Subtotal
                }).ToList()
            };

            return new JsonResult(dto);
        }

        // ── DTO interno para deserializar la tabla del cliente ────────────
        public class DetalleInput
        {
            public int ProductoId { get; set; }
            public string Nombre { get; set; } = "";
            public decimal PrecioUnitario { get; set; }
            public int Cantidad { get; set; }
        }
    }
}
