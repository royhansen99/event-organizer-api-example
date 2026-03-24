
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using EventOrganizerApi.Seeders;
using EventOrganizerApi.Controllers;
using EventOrganizerApi.Services;

namespace EventOrganizerApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDb>(options =>
        {
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
        
            options.UseSeeding((context, _) =>
            {
                EventSeeder.Seed((AppDb)context, null);
            });
        });

        builder.Services.AddScoped<SubmissionService>();

        // For enum properties, automatically convert strings to enum.
        builder.Services.ConfigureHttpJsonOptions(options => {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        builder.Services.AddAuthorization();

        builder.Services.AddAuthentication(TokenAuthenticationOptions.DefaultScheme)
            .AddScheme<TokenAuthenticationOptions, TokenAuthenticationHandler>(
                TokenAuthenticationOptions.DefaultScheme, options => { }
            );
        
        builder.Services.AddOpenApi(options =>
        {
            var referenceName = "BearerAuth";

            // Add token auth specification
            options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme> {
                    {
                        referenceName,
                        new OpenApiSecurityScheme {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            In = ParameterLocation.Header,
                            Description = "Enter your plain-text token."
                        }
                    }
                };

                return Task.CompletedTask;
            });

            // Only use token auth specification on endpoints with
            // RequireAuthorization() auth policy.
            options.AddOperationTransformer((operation, context, ct) =>
            {
                var authMetadata = context.Description.ActionDescriptor.EndpointMetadata;
                
                if (authMetadata.Any(m => m is IAuthorizeData))
                {
                    operation.Security ??= [];
                    operation.Security.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(referenceName, context.Document)] = []
                    });
                }
                
                return Task.CompletedTask;
            });
        });

        // Enable validation through annotations in Requests.
        builder.Services.AddValidation();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapSubmissionRoutes();

        app.MapEventRoutes();

        app.Run();
    }
}
