using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using AppCore.Services;
using FluentValidation;
using Infrastructure.Data;
using Infrastructure.Handlers;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Users;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Npgsql;
using PublicApi.Endpoints.Addons;
using Scalar.AspNetCore;

namespace PublicApi;

public sealed class Program
{
    // TODO: consider removing Mapster in favor for implementing manual mapping or another lightweight
    // TODO: remove default values in DB
    public static async Task Main(string[] args)
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddValidatorsFromAssembly(
            Assembly.GetExecutingAssembly(),
            ServiceLifetime.Transient
        );

        builder.Services.AddFluentValidationRulesToOpenApi();

        builder.Services.AddOpenApi(o =>
        {
            o.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
            o.AddFluentValidationRules();
            o.AddDocumentTransformer<CookieSecuritySchemeTransformer>();
            o.AddOperationTransformer<AuthOperationTransformer>();
            o.AddOperationTransformer<OperationIdTransformer>();
            o.AddSchemaTransformer<EnumTypeSchemaTransformer>();
            o.CreateSchemaReferenceId = jsonTypeInfo =>
            {
                var schemaId = OpenApiOptions.CreateDefaultSchemaReferenceId(jsonTypeInfo);
                var ns = jsonTypeInfo.Type.Namespace ?? "";
                if (schemaId != null && ns.Contains("Endpoints"))
                {
                    var folder = ns.Split('.').Last();
                    schemaId = $"{folder}{schemaId}";
                }
                return schemaId;
            };
        });

        builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());

        builder.Services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Instance ??= context.HttpContext.Request.Path.Value;
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });

        builder
            .Services.AddDataProtection()
            .SetApplicationName("Revomed")
            .PersistKeysToDbContext<PostgresDbContext>();

        builder
            .Services.AddIdentityCore<Account>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.SignIn.RequireConfirmedEmail = true;
                o.SignIn.RequireConfirmedAccount = true;

                o.Password.RequiredLength = 8;
                o.Password.RequireDigit = true;
                o.Password.RequireLowercase = true;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;

                o.Lockout.AllowedForNewUsers = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<PostgresDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        builder
            .Services.AddAuthentication(o =>
            {
                o.DefaultScheme = IdentityConstants.ApplicationScheme;
                o.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
            })
            .AddIdentityCookies();

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IUserClaimsPrincipalFactory<Account>, AccountClaimsPrincipalFactory>();

        builder.Services.AddScoped<IUserConfirmation<Account>, AccountConfirmation>();

        builder.Services.ConfigureApplicationCookie(o =>
        {
            o.Cookie.Name = "revomed_session";
            o.Cookie.HttpOnly = true;
            o.Cookie.IsEssential = true;
            o.Cookie.SameSite = SameSiteMode.Strict;
            o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            o.ExpireTimeSpan = TimeSpan.FromDays(7);
            o.SlidingExpiration = true;

            // This is an API: return 401/403 instead of redirecting to a login page.
            // UseStatusCodePages turns the empty responses into problem details.
            o.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
            o.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero);

        builder.Services.AddSingleton<Argon2Hasher>();
        builder.Services.AddSingleton<IPasswordHasher<Account>>(sp => sp.GetRequiredService<Argon2Hasher>());

        builder.Services.AddHttpClient<IInsuranceProvider, CnamInsuranceProvider>(o =>
        {
            o.BaseAddress = new Uri("https://aoam.cnam.gov.md:10202");
            o.Timeout = TimeSpan.FromSeconds(10);
            o.DefaultRequestHeaders.Add("Origin", "https://aoam.cnam.gov.md:10201");
        });

        builder
            .Services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        builder.Services.AddAuthorization();

        builder.Services.AddHostedService<IdentitySeedHostedService>();
        builder.Services.AddScoped<IAccountService, AccountService>();
        builder.Services.AddScoped<IProcessVisitService, ProcessVisitService>();
        builder.Services.AddScoped<IPatientRepository, PatientRepository>();
        builder.Services.AddScoped<IVisitRepository, VisitRepository>();
        builder.Services.AddScoped<IVisitTemplateRepository, VisitTemplateRepository>();
        builder.Services.AddScoped<ITriageRepository, TriageRepository>();
        builder.Services.AddScoped<IVisitSuggestionRepository, VisitSuggestionRepository>();

        // The fallback keeps build-time tooling (OpenAPI document generation) working
        // without a configured database. Runtime requests still need a real database.
        var connectionString =
            builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=revomed;Username=postgres;Password=postgres";

        var dataSource = new NpgsqlDataSourceBuilder(connectionString).EnableDynamicJson().Build();

        builder.Services.AddDbContext<PostgresDbContext>(options => options.UseNpgsql(dataSource));

        builder.Services.ConfigureHttpJsonOptions(o =>
        {
            o.SerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi().AllowAnonymous();
            app.MapScalarApiReference(options =>
                    options.AddPreferredSecuritySchemes(IdentityConstants.ApplicationScheme)
                )
                .AllowAnonymous();
        }

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapEndpoints();
        app.MapGet(
                "/debug/claims",
                (ClaimsPrincipal user) => user.Claims.Select(c => new { c.Type, c.Value })
            )
            .RequireAuthorization()
            .WithMetadata(new OperationIdMetadata("debugClaims"));
        app.Run();
    }

    internal sealed class CookieSecuritySchemeTransformer : IOpenApiDocumentTransformer
    {
        public Task TransformAsync(
            OpenApiDocument document,
            OpenApiDocumentTransformerContext context,
            CancellationToken ct
        )
        {
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
            {
                [IdentityConstants.ApplicationScheme] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Cookie,
                    Name = "revomed_session",
                },
            };
            return Task.CompletedTask;
        }
    }

    sealed class AuthOperationTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken ct
        )
        {
            var hasAllowAnonymous = context
                .Description.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>()
                .Any();

            if (!hasAllowAnonymous)
            {
                operation.Security ??= [];
                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecuritySchemeReference(
                                IdentityConstants.ApplicationScheme,
                                context.Document
                            )
                        ] = [],
                    }
                );
            }

            return Task.CompletedTask;
        }
    }

    sealed class OperationIdTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken ct
        )
        {
            var operationId = context
                .Description.ActionDescriptor.EndpointMetadata.OfType<OperationIdMetadata>()
                .Select(metadata => metadata.OperationId)
                .FirstOrDefault();

            if (operationId is not null)
            {
                operation.OperationId = operationId;
            }

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// .NET emits enum schemas as <c>{ "enum": [...] }</c> without a JSON Schema type.
    /// Clients like ng-openapi-gen need the type to treat them as enums rather than plain types.
    /// </summary>
    sealed class EnumTypeSchemaTransformer : IOpenApiSchemaTransformer
    {
        public Task TransformAsync(
            OpenApiSchema schema,
            OpenApiSchemaTransformerContext context,
            CancellationToken ct
        )
        {
            if (schema.Type is null && schema.Enum is { Count: > 0 } values)
            {
                schema.Type = values[0] switch
                {
                    JsonValue value when value.TryGetValue<string>(out _) => JsonSchemaType.String,
                    JsonValue value
                        when value.TryGetValue<int>(out _) || value.TryGetValue<long>(out _) =>
                        JsonSchemaType.Integer,
                    JsonValue value
                        when value.TryGetValue<double>(out _)
                            || value.TryGetValue<decimal>(out _) => JsonSchemaType.Number,
                    _ => null,
                };
            }

            return Task.CompletedTask;
        }
    }
}
