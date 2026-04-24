using FacturacionHeladeria.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FacturacionHeladeria.Pages
{
    public class InvetarioModel : PageModel
    {

        private readonly AppDbContext _context;
        public InvetarioModel(AppDbContext context)
        {
            _context = context;
        }


        [BindProperty]
        public Inventario Inventario { get; set; }
        public List<Inventario> ListaInventarios { get; set; }
        public List<Producto> Productos { get; set; }
        public void OnGet()
        {
            UpdateInventaryProducts();
            Productos = _context.Productos.Where(x => x.Estatus == 1).ToList();
            ListaInventarios = _context.Inventarios.Include(x => x.Producto).ToList();
        }

        public async Task<IActionResult> OnPostEditarAsync(int id)
        {
            ListaInventarios = _context.Inventarios.Include(x => x.Producto).ToList();
            Inventario = await _context.Inventarios.FindAsync(id);
            Productos = _context.Productos.Where(x => x.Estatus == 1).ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var productoDb = await _context.Productos.FindAsync(id);

            _context.Productos.Remove(productoDb);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Producto Eliminado correctamente!";

            ListaInventarios = _context.Inventarios.Include(x => x.Producto).ToList();
            Productos = _context.Productos.Where(x => x.Estatus == 1).ToList();
            return Page();
        }

        //Metodo para guardar el Producto
        public async Task<IActionResult> OnPostAsync()
        {

            // Validar que el Nombre no esta vacio
         
            if (Inventario.Id > 0)
            {
                var InventarioDb = await _context.Inventarios.FindAsync(Inventario.Id);

                if (InventarioDb != null)
                {
                    InventarioDb.Stock = Inventario.Stock;
                    InventarioDb.StockMinimo = Inventario.StockMinimo;
                    InventarioDb.Estatus = Inventario.Estatus;
                   
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Producto Modificado correctamente!";
                    ModelState.Clear();
                    Inventario = new Inventario();
                    Inventario.Estatus = 1;
                }
            }
            else
            {
                //Guardo los datos del Producto - Usando el DbContext que es quien traduce a la base de datos
                //y le da ordenes
                _context.Inventarios.Add(Inventario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Producto creado correctamente!";
            }
            ListaInventarios = _context.Inventarios.Include(x => x.Producto).ToList();
            Productos = _context.Productos.Where(x => x.Estatus == 1).ToList();

            return Page();
        }


        private void UpdateInventaryProducts()
        {
            var productos = _context.Productos.Where(x => x.Estatus == 1).ToList();

            foreach(var product in productos)
            {
                var existeEnInventario = _context.Inventarios.Any(x=>x.ProductoId == product.Id);
                if (!existeEnInventario) {
                    _context.Inventarios.Add(new Inventario()
                    {
                        ProductoId = product.Id,
                        Stock = 0,
                        StockMinimo = 10,
                        Estatus = 1,
                        Producto = product
                    });
                    _context.SaveChanges();
                }

            }

        }
    }
}
