using ApiProductos.Helpers;
using System.Net;
using System.Text.Json;

namespace ApiProductos.Middlewares
{
    public class ErrorMiddleware
    {
        private readonly RequestDelegate next;

        public ErrorMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var response = ApiResponse<string>.Fail("Error interno", new List<string> { ex.Message });

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}