using InsuranceApi.Attributes;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace InsuranceApi.Middleware;

public class DeprecationHeaderMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint is not null)
        {
            var deprecated = endpoint.Metadata.GetMetadata<DeprecatedAttribute>()
                          ?? GetFromControllerAction(endpoint);

            if (deprecated is not null)
            {
                var sunsetDate = deprecated.SunsetDate.ToString("yyyy-MM-dd");
                context.Response.Headers["Deprecation"] = "true";
                context.Response.Headers["Sunset"] = sunsetDate;
                context.Response.Headers["Link"] = $"<{deprecated.ReplacedBy}>; rel=\"successor-version\"";
            }
        }

        await next(context);
    }

    private static DeprecatedAttribute? GetFromControllerAction(Endpoint endpoint)
    {
        var descriptor = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
        if (descriptor is null) return null;

        return descriptor.MethodInfo.GetCustomAttributes(typeof(DeprecatedAttribute), true)
                   .FirstOrDefault() as DeprecatedAttribute
               ?? descriptor.ControllerTypeInfo.GetCustomAttributes(typeof(DeprecatedAttribute), true)
                   .FirstOrDefault() as DeprecatedAttribute;
    }
}
