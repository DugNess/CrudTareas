using System.Net;
using System.Text.Json;

namespace CrudTareas.Middlewares
{
    public class NotFoundMiddleware
    {
        private readonly RequestDelegate _next;

        public NotFoundMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            // Si no encontró la ruta (404)
            if (context.Response.StatusCode == (int)HttpStatusCode.NotFound &&
                !context.Response.HasStarted)
            {
                context.Response.ContentType = "application/json";

                var response = new
                {
                    status = 404,
                    error = "Recurso no encontrado",
                    detail = $"La ruta {context.Request.Path} no existe o el recurso solicitado no se encontró."
                };

                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }
    }

    public static class NotFoundMiddlewareExtensions
    {
        public static IApplicationBuilder UseNotFoundMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<NotFoundMiddleware>();
        }
    }
}
