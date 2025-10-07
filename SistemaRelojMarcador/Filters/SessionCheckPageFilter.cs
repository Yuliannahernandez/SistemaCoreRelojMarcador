using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SistemaRelojMarcador.Filters
{
    public class SessionCheckPageFilter : IPageFilter
    {
        private readonly string[] _paginasPublicas = { "/Login", "/Error" };

        public void OnPageHandlerSelected(PageHandlerSelectedContext context) { }

        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            var pagePath = context.ActionDescriptor.ViewEnginePath ?? string.Empty;

            // Permitir acceso a páginas públicas
            if (_paginasPublicas.Any(p => pagePath.Contains(p, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            // Verificar sesión
            var identificacion = context.HttpContext.Session.GetString("UsuarioIdentificacion");
            if (string.IsNullOrEmpty(identificacion))
            {
                context.Result = new RedirectToPageResult("/Login");
            }
        }

        public void OnPageHandlerExecuted(PageHandlerExecutedContext context) { }
    }
}