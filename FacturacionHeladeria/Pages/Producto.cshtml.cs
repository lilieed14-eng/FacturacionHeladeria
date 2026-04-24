using FacturacionHeladeria.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionHeladeria.Pages
{
    public class ProductoModel : PageModel
    {

        private readonly AppDbContext _context;
        public ProductoModel(AppDbContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Producto Producto { get; set; }
        public List<Producto> ListaProductos { get; set; }
        public void OnGet()
        {
            ListaProductos = _context.Productos.ToList();
        }

        public async Task<IActionResult> OnPostEditarAsync(int id)
        {
            ListaProductos = _context.Productos.ToList();

            Producto = await _context.Productos.FindAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var productoDb = await _context.Productos.FindAsync(id);

            _context.Productos.Remove(productoDb);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Producto Eliminado correctamente!";

            ListaProductos = _context.Productos.ToList();
            return Page();
        }

        //Metodo para guardar el Producto
        public async Task<IActionResult> OnPostAsync()
        {

            // Validar que el Nombre no esta vacio
            if (string.IsNullOrEmpty(Producto.Nombre))
            {
                TempData["ValidationMessage"] = "Campo nombre es requerido.";
                return Page();
            }
         
            
           
            if (string.IsNullOrEmpty(Producto.Sabor))
            {
                TempData["ValidationMessage"] = "Campo Sabor es requerido.";
                return Page();
            }
            
            if (Producto.Precio <= 0)
            {
                TempData["ValidationMessage"] = "Precio no es valido.";
                return Page();
            }

            if (Producto.Id > 0)
            {
                var ProductoDb = await _context.Productos.FindAsync(Producto.Id);

                if (ProductoDb != null)
                {
                    ProductoDb.Nombre = Producto.Nombre;
                    ProductoDb.Categoria = Producto.Categoria;
                    ProductoDb.Precio = Producto.Precio;
                    ProductoDb.Sabor = Producto.Sabor;
                    ProductoDb.Estatus = Producto.Estatus;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Producto Modificado correctamente!";
                    ModelState.Clear();
                    Producto = new Producto();
                    Producto.Estatus = 1;
                }
            }
            else
            {
                //Guardo los datos del Producto - Usando el DbContext que es quien traduce a la base de datos
                //y le da ordenes
                _context.Productos.Add(Producto);
                await _context.SaveChangesAsync();

                _context.Inventarios.Add(new Inventario()
                {
                    ProductoId = Producto.Id,
                    Stock = 0,
                    StockMinimo = 10,
                    Estatus = 1,
                    Producto = Producto
                });
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Producto creado correctamente!";
            }
            ListaProductos = _context.Productos.ToList();

            return Page();
        }
    }
}
