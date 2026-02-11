using LogInCredential.Data;

public class TokenBlacklistMiddleware
{
    private readonly RequestDelegate _next;

    public TokenBlacklistMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();

        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
        {
            var token = authHeader.Replace("Bearer ", "");

            // ✅ CHECK IF TOKEN EXISTS IN DB
            bool exists = db.TokenBlacklist.Any(x => x.Token == token);

            if (!exists)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid or logged out token ❌");
                return;
            }
        }

        await _next(context);
    }
}
