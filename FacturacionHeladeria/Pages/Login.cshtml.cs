using FacturacionHeladeria.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FacturacionHeladeria.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;

        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        //VARIABLE QUE TRAE LA INFORMACION AL GUARDAR
        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        //Representa los campos que tengo en mi html
        public class InputModel
        {
            //Mensaje de validacion del campo usuario
            [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
            public string NombreUsuario { get; set; } = string.Empty;

            //Mensaje de validacion del campo usuario
            [Required(ErrorMessage = "La contraseña es obligatoria.")]
            public string Contrasena { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            //VALIDAR DATOS COMPLETOS EN LOS CAMPOS 
            if (!ModelState.IsValid)
                return Page();
            //VALIDAR DATOS EN LA BASE DE DATOS  
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.NombreUsuario == Input.NombreUsuario &&
                    u.Contrasena == Input.Contrasena &&
                    u.Estatus == 1);

            //VALIDAR QUE EXISTE USUARIO Y CONTRASENA
            if (usuario is null)
            {
                ErrorMessage = "Usuario o contraseña incorrectos.";
                return Page();
            }

            //GUARDO EN SECCION EL USUARIO QUE ESTA LOGUEADO EN EL SISTEMA
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
            HttpContext.Session.SetString("NombreCompleto", $"{usuario.Nombre} {usuario.Apellido}");
            HttpContext.Session.SetInt32("NivelAcceso", usuario.NivelAcceso);
           
            return RedirectToPage("/Index");
        }

    }
}
