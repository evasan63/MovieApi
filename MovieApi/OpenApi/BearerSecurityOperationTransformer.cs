using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace MovieApi.OpenApi
{
    public class BearerSecurityOperationTransformer
        : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {
            var metadata = context.Description
                .ActionDescriptor.EndpointMetadata;

            var allowAnonymous = metadata
                .OfType<IAllowAnonymous>().Any();

            var requiresAuthorization = metadata
                .OfType<IAuthorizeData>().Any();

            if (!allowAnonymous && requiresAuthorization)
            {
                operation.Security ??=
                    new List<OpenApiSecurityRequirement>();

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer",
                            context.Document)] = new List<string>()
                    });
            }

            return Task.CompletedTask;
        }
    }
}
