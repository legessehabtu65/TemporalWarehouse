using TemporalWarehouse.Api;
using TemporalWarehouse.Application;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Infrastructure;
using TemporalWarehouse.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add presentation layer services (Controllers, Swagger, JWT)
builder.Services.AddPresentation(builder.Configuration, builder.Environment);

// Add application layer services (MediatR, FluentValidation, pipeline behaviors)
builder.Services.AddApplication();

// Add infrastructure layer services (DbContext, repositories, unit of work)
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.IsEnvironment("Testing"));

var app = builder.Build();

// Seed database with initial data
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    await DataSeeder.SeedAsync(context, passwordHasher);
}

// Configure the HTTP request pipeline (middleware, routing)
app.UsePresentation();

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
