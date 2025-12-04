using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using TemporalWarehouse.Api.Middleware;

namespace TemporalWarehouse.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        // Add controllers
        services.AddControllers();

        // Configure CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:3000")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials(); // Required for JWT tokens in cookies/headers
            });
        });

        // Configure JWT Authentication
        // In Testing environment, skip JWT validation to allow anonymous access for integration tests
        var isTesting = environment.IsEnvironment("Testing");
        
        if (!isTesting)
        {
            var jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured");
            var jwtIssuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured");
            var jwtAudience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });
        }
        else
        {
            // In testing environment, allow anonymous access
            services.AddAuthentication();
        }

        services.AddAuthorization(options =>
        {
            // In testing environment, allow anonymous by default
            if (isTesting)
            {
                options.FallbackPolicy = null; // Allow anonymous
            }
        });

        // Swagger/OpenAPI
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }

    public static WebApplication UsePresentation(this WebApplication app)
    {
        // Configure the HTTP request pipeline
        
        // Global exception handler - registered first, catches all exceptions except ValidationException
        // ValidationException is rethrown so ValidationExceptionMiddleware can handle it
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
        
        // Validation exception handler - handles ValidationException specifically
        // Registered after GlobalExceptionHandlerMiddleware, so it catches ValidationException
        // before it propagates back to GlobalExceptionHandlerMiddleware
        app.UseMiddleware<ValidationExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Enable CORS (must be before UseAuthentication and UseAuthorization)
        app.UseCors("AllowFrontend");

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}


