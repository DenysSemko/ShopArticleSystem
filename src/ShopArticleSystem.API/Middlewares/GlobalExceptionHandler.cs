using Microsoft.AspNetCore.Diagnostics;
using ShopArticleSystem.API.Common;
using ShopArticleSystem.SharedKernel;

namespace ShopArticleSystem.API.Middlewares;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception occurred");

        if (exception is BadHttpRequestException badRequestEx)
        {
            var result = ErrorHandler.Handle(Error.Validation(
                code: "article.validation",
                description: badRequestEx.StatusCode is >= 400 and < 500
                    ? "Invalid request payload. Ensure the request body is well-formed."
                    : "Invalid request payload."));
            
            await result.ExecuteAsync(httpContext);
            return true;
        }

        var fallback = ErrorHandler.Handle(Error.Problem(
            code: "general.unhandled",
            description: "An unexpected error occurred"));
        
        await fallback.ExecuteAsync(httpContext);
        
        return true;
    }
}