using SmartProductCatalog.Exceptions;

namespace SmartProductCatalog.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (ProductNotFoundException ex)
        {
            logger.LogWarning(ex, "Product was not found.");
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsync(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled application exception.");
            context.Response.Redirect("/Error");
        }
    }
}
