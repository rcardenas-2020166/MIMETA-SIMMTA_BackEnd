using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using MIMETAWebAPI.Application.Auth.Interface;

namespace MIMETAWebAPI.Middleware
{
    public class SessionValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public SessionValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserSessionService sessionService)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var sessionId = ExtractSessionIdFromToken(token);
                    
                    if (!string.IsNullOrEmpty(sessionId))
                    {
                        var isActive = await sessionService.IsSessionActiveAsync(sessionId);
                        
                        if (!isActive)
                        {
                            context.Response.StatusCode = 401;
                            context.Response.ContentType = "application/json";
                            var response = new { message = "Sesión inválida o expirada" };
                            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                            return;
                        }
                    }
                }
                catch
                {
                }
            }

            await _next(context);
        }

        private string ExtractSessionIdFromToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(token) as JwtSecurityToken;
                return jsonToken?.Claims.FirstOrDefault(x => x.Type == "SessionId")?.Value;
            }
            catch
            {
                return null;
            }
        }
    }
}
