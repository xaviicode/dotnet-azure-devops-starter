using ModernApi.Models;
using ModernApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IProductService, ProductService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Health check
app.MapGet("/health", () => Results.Ok(new { status = "healthy", framework = ".NET 8", timestamp = DateTime.UtcNow }))
   .WithName("HealthCheck")
   .WithOpenApi();

// Products endpoints
app.MapGet("/api/products", (IProductService svc) =>
    Results.Ok(svc.GetAll()))
   .WithName("GetProducts")
   .WithOpenApi();

app.MapGet("/api/products/{id}", (int id, IProductService svc) =>
    svc.GetById(id) is Product p ? Results.Ok(p) : Results.NotFound())
   .WithName("GetProductById")
   .WithOpenApi();

app.MapPost("/api/products", (Product product, IProductService svc) =>
{
    if (string.IsNullOrWhiteSpace(product.Name))
        return Results.BadRequest("Product name is required.");
    var created = svc.Create(product);
    return Results.Created($"/api/products/{created.Id}", created);
})
.WithName("CreateProduct")
.WithOpenApi();

app.Run();

// Partial class for testing
public partial class Program { }
