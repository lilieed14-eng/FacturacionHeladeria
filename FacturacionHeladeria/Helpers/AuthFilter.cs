using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FacturacionHeladeria.Helpers
{
    public class AuthFilter : IPageFilter
    {
        // Páginas que NO requieren login
        private static readonly HashSet<string> _paginasPublicas = new(StringComparer.OrdinalIgnoreCase)
        {
            "/Login",
            "/Error"
        };

        public void OnPageHandlerSelected(PageHandlerSelectedContext context) { }
        public void OnPageHandlerExecuted(PageHandlerExecutedContext context) { }

        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            var pagina = context.ActionDescriptor.ViewEnginePath; // ej: "/Login"

            if (_paginasPublicas.Contains(pagina))
                return; // dejar pasar sin verificar

            var usuarioId = context.HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId is null)
            {
                context.Result = new RedirectToPageResult("/Login");
            }
        }
    }
}
