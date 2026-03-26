using InsuranceApi.Attributes;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace InsuranceApi.Middleware;

public class DeprecatedOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.ActionDescriptor is not ControllerActionDescriptor descriptor)
            return;

        var deprecated = descriptor.MethodInfo.GetCustomAttributes(typeof(DeprecatedAttribute), true)
                             .FirstOrDefault() as DeprecatedAttribute
                         ?? descriptor.ControllerTypeInfo.GetCustomAttributes(typeof(DeprecatedAttribute), true)
                             .FirstOrDefault() as DeprecatedAttribute;

        if (deprecated is null) return;

        operation.Deprecated = true;
        operation.Description += $"\n\n> **DEPRECATED** since v{deprecated.DeprecatedInVersion}. " +
                                  $"Sunset: {deprecated.SunsetDate:yyyy-MM-dd}. " +
                                  $"Reason: {deprecated.Reason}. " +
                                  $"Use: {deprecated.ReplacedBy}";
    }
}
