using FacturacionHeladeria.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FacturacionHeladeria.Pages
{
    /// /// <summary>
    /// Modelo de la página para la gestión de usuarios (CRUD).
    /// Permite listar, crear, editar y eliminar usuarios.
    /// </summary>
    public class UsuarioModel : PageModel
    {
        private readonly AppDbContext _context;
        public UsuarioModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Usuario Usuario { get; set; }

        public List<Usuario> ListaUsuarios { get; set; }

        public void OnGet()
        {
            ListaUsuarios = _context.Usuarios.ToList();
        }

        public async Task<IActionResult> OnPostEditarAsync(int id)
        {
            ListaUsuarios = _context.Usuarios.ToList();
            
            Usuario = await _context.Usuarios.FindAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var usuarioDb = await _context.Usuarios.FindAsync(id);

            _context.Usuarios.Remove(usuarioDb);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Usuario Eliminado correctamente!";

            ListaUsuarios = _context.Usuarios.ToList();
            return Page();
        }

        //Metodo para guardar el usuario
        public async Task<IActionResult> OnPostAsync()
        {
           
            // Validar que el Nombre no esta vacio
            if (string.IsNullOrEmpty(Usuario.Nombre))
            {
                TempData["ValidationMessage"] = "Campo nombre es requerido.";
                return Page();
            }
            // Validar que el Apellido no esta vacio
            if (string.IsNullOrEmpty(Usuario.Apellido))
            {
                TempData["ValidationMessage"] = "Campo apellido es requerido.";
                return Page();
            }
            // Validar que el nombre usuario no esta vacio
            if (string.IsNullOrEmpty(Usuario.NombreUsuario))
            {
                TempData["ValidationMessage"] = "Campo usuario es requerido.";
                return Page();
            }
            // Validar que la contraseña no este vacia
            if (string.IsNullOrEmpty(Usuario.Contrasena))
            {
                TempData["ValidationMessage"] = "Campo contrasena es requerido.";
                return Page();
            }

            if(Usuario.Id > 0 )
            {
                //Modificar el usuario por el Id
                var usuarioDb = await _context.Usuarios.FindAsync(Usuario.Id);

                if (usuarioDb != null)
                {
                    usuarioDb.Nombre = Usuario.Nombre;
                    usuarioDb.Apellido = Usuario.Apellido;
                    usuarioDb.NombreUsuario = Usuario.NombreUsuario;
                    usuarioDb.Contrasena = Usuario.Contrasena;
                    usuarioDb.NivelAcceso = Usuario.NivelAcceso;
                    usuarioDb.Estatus = Usuario.Estatus;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Usuario Modificado correctamente!";
                    Usuario = new Usuario();
                    Usuario.Estatus = 1;
                    ModelState.Clear();
                }
            }
            else
            {   //Guardar
                //Guardo los datos del usuario - Usando el DbContext que es quien traduce a la base de datos
                //y le da ordenes
                _context.Usuarios.Add(Usuario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Usuario creado correctamente!";
            }
            ListaUsuarios = _context.Usuarios.ToList();

            return Page();
        }
    }
}
