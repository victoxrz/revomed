using System.Reflection;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using AppCore.Services;
using FluentValidation;
using Infrastructure.Configuration;
using Infrastructure.Data;
using Infrastructure.Handlers;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Users;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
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
    public static void Main(string[] args)
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddValidatorsFromAssembly(
            Assembly.GetExecutingAssembly(),
            ServiceLifetime.Transient
        );

        builder.Services.AddFluentValidationRulesToOpenApi();

        builder.Services.AddOpenApi(options =>
        {
            options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
            options.AddFluentValidationRules();
            options.AddDocumentTransformer<CookieSecuritySchemeTransformer>();
            options.AddOperationTransformer<AuthOperationTransformer>();
            options.CreateSchemaReferenceId = jsonTypeInfo =>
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

        builder.Services.AddSingleton<HashProvider>();

        builder.Services.AddHttpClient<IInsuranceProvider, CnamInsuranceProvider>(o =>
        {
            o.BaseAddress = new Uri("https://aoam.cnam.gov.md:10202");
            o.Timeout = TimeSpan.FromSeconds(10);
            o.DefaultRequestHeaders.Add("Origin", "https://aoam.cnam.gov.md:10201");
        });

        builder
            .Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "revomed_session";
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;

                options.Events.OnRedirectToLogin = ctx =>
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = ctx =>
                {
                    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

        builder
            .Services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        builder.Services.AddAuthorization();

        builder.Services.AddScoped<IProcessVisitService, ProcessVisitService>();
        builder.Services.AddScoped<IPatientRepository, PatientRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IVisitRepository, VisitRepository>();
        builder.Services.AddScoped<IVisitTemplateRepository, VisitTemplateRepository>();
        builder.Services.AddScoped<IMedicRepository, MedicRepository>();
        builder.Services.AddScoped<ITriageRepository, TriageRepository>();
        builder.Services.AddScoped<IVisitSuggestionRepository, VisitSuggestionRepository>();

        var dataSource = new NpgsqlDataSourceBuilder(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
            .EnableDynamicJson()
            .Build();

        builder.Services.AddDbContext<PostgresDbContext>(options => options.UseNpgsql(dataSource));

        builder.Services.ConfigureHttpJsonOptions(o =>
        {
            o.SerializerOptions.PropertyNamingPolicy = JsonConfiguration
                .CamelCaseOptions
                .PropertyNamingPolicy;
            o.SerializerOptions.DictionaryKeyPolicy = JsonConfiguration.CamelCaseOptions.DictionaryKeyPolicy;
            o.SerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict;
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi().AllowAnonymous();
            app.MapScalarApiReference(options =>
                    options.AddPreferredSecuritySchemes(CookieAuthenticationDefaults.AuthenticationScheme)
                )
                .AllowAnonymous();
        }

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapEndpoints();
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
                [CookieAuthenticationDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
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
                                CookieAuthenticationDefaults.AuthenticationScheme,
                                context.Document
                            )
                        ] = [],
                    }
                );
            }

            return Task.CompletedTask;
        }
    }
}
