using Domain.Enums;
using FluentValidation;

namespace PublicApi.Endpoints.Addons;

public static class RouteHandlerBuilderExtensions
{
    public static TBuilder RequireRoles<TBuilder>(this TBuilder builder, params UserRole[] roles)
        where TBuilder : IEndpointConventionBuilder
    {
        var roleNames = roles.Select(r => r.ToString());
        return builder.RequireAuthorization(policy => policy.RequireRole(roleNames));
    }

    /// <summary>
    /// Adds validation filter for the specified request type. The request to validate is selected by its index in the handler method parameters. Default is 0 (the first parameter).
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <param name="builder"></param>
    /// <param name="argIndex"></param>
    /// <returns></returns>
    public static RouteHandlerBuilder WithValidation<TRequest>(
        this RouteHandlerBuilder builder,
        int argIndex = 0
    )
    {
        return builder
            .AddEndpointFilter(
                async (invocationContext, next) =>
                {
                    var validator = invocationContext.HttpContext.RequestServices.GetRequiredService<
                        IValidator<TRequest>
                    >();
                    var res = await validator.ValidateAsync(
                        invocationContext.GetArgument<TRequest>(argIndex),
                        invocationContext.HttpContext.RequestAborted
                    );

                    if (!res.IsValid)
                    {
                        return TypedResults.ValidationProblem(res.ToDictionary());
                    }

                    return await next(invocationContext);
                }
            )
            .ProducesValidationProblem();
    }

    public static TBuilder WithAutoValidation<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.AddEndpointFilterFactory(
            (factoryContext, next) =>
            {
                var isService =
                    factoryContext.ApplicationServices.GetRequiredService<IServiceProviderIsService>();

                var targets = factoryContext
                    .MethodInfo.GetParameters()
                    .Select(p =>
                        (p.Position, ValidatorType: typeof(IValidator<>).MakeGenericType(p.ParameterType))
                    )
                    .Where(t => isService.IsService(t.ValidatorType))
                    .ToArray();

                if (targets.Length == 0)
                    return next; // no overhead for this endpoint

                return async context =>
                {
                    foreach (var (position, validatorType) in targets)
                    {
                        var argument = context.Arguments[position];
                        if (argument is null)
                            continue;

                        var validator = (IValidator)
                            context.HttpContext.RequestServices.GetRequiredService(validatorType);

                        var result = await validator.ValidateAsync(
                            new ValidationContext<object>(argument),
                            context.HttpContext.RequestAborted
                        );

                        if (!result.IsValid)
                            return TypedResults.ValidationProblem(result.ToDictionary());
                    }

                    return await next(context);
                };
            }
        );
    }
}
