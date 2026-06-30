using System.Net;
using System.Text.Json;
using TiendaProductos.Aplicacion.Excepciones;
using TiendaProductos.WebApi.Middleware;

namespace TiendaProductos.WebApi.Middleware
{
    public class ManejadorExcepcionesMiddleware
    {
        private readonly RequestDelegate _next;
        public ManejadorExcepcionesMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await ManejarExcepcion(context, ex);
            }
        }

        private Task ManejarExcepcion(HttpContext context, Exception ex) 
        {
            HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var resultado = string.Empty;

            switch (ex)
            {
                case TiendaProductos.Dominio.Excepciones.ExcepcionDeReglaDeNegocio:
                    httpStatusCode = HttpStatusCode.BadRequest;
                    resultado = JsonSerializer.Serialize(ex.Message);
                    break;
                case ExcepcionNoEncontrado:
                    httpStatusCode = HttpStatusCode.NotFound;
                    resultado = JsonSerializer.Serialize(ex.Message);
                    break;
            }

            context.Response.StatusCode = (int)httpStatusCode;
            return context.Response.WriteAsync(resultado);  
        }
    }
}

public static class ManejadorExcepcionesMiddlewareExtensions
{
    public static IApplicationBuilder UseManejadorExcepcionesMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ManejadorExcepcionesMiddleware>();
    }
}
