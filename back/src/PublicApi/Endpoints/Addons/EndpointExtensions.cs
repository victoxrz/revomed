using System.Reflection;

namespace PublicApi.Endpoints.Addons;

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        var endpointTypes = assembly.DefinedTypes.Where(type =>
            typeof(BaseEndpoint).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract
        );

        foreach (var type in endpointTypes)
        {
            services.AddTransient(typeof(BaseEndpoint), type);
        }

        return services;
    }

    public static IApplicationBuilder MapEndpoints(this WebApplication app)
    {
        var endpoints = app.Services.GetRequiredService<IEnumerable<BaseEndpoint>>();
        var api = app.MapGroup("/api");

        foreach (var endpoint in endpoints)
        {
            endpoint
                .Configure(api)
                .WithTags(endpoint.Tag)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .WithMetadata(new OperationIdMetadata(GetOperationId(endpoint)));
        }

        return app;
    }

    private static string GetOperationId(BaseEndpoint endpoint)
    {
        var tag = endpoint.Tag;
        return $"{char.ToLowerInvariant(tag[0])}{tag[1..]}{endpoint.GetType().Name}";
    }
}
