using System.Text.Json;

namespace CrudTareas.Middlewares
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            if (context.Items.ContainsKey("ModelStateErrors"))
            {
                var errors = context.Items["ModelStateErrors"];
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";

                var json = JsonSerializer.Serialize(new
                {
                    status = 400,
                    error = "Se produjeron errores de validación.",
                    detail = errors
                });

                await context.Response.WriteAsync(json);
            }
        }
    }

    public static class ValidationMiddlewareExtensions
    {
        public static IApplicationBuilder UseValidationMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ValidationMiddleware>();
        }
    }
}
