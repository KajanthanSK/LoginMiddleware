using LoginUsingMiddleware.Models;
using System.Text.Json;

namespace LoginUsingMiddleware.Middleware
{
    public class LoginMiddleware
    {
        private readonly RequestDelegate _next;

        public LoginMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            if(context.Request.Path=="/login" &&
                context.Request.Method=="POST")
            {
                using var reader = new StreamReader(context.Request.Body);
                var body = await reader.ReadToEndAsync();

                var loginData = System.Text.Json.JsonSerializer.Deserialize<LoginRequest>(body);

                if (loginData?.Username == "admin" &&
                    loginData?.Password == "1234")
                {
                    context.Response.ContentType = "application/json";

                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(new
                        {
                            Message = "Login Successful"
                        }));
                }
                else
                {
                    context.Response.StatusCode = 401;
                    context.Response.ContentType = "application/json";

                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(new
                        {
                            Message = "Invalid Credentials"
                        }));
                }

                return;
            }
            await _next(context);
        }
    }
}
