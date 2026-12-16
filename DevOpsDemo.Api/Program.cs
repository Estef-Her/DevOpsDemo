using DevOpsDemo.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controladores
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DevOps Demo API",
        Version = "v1"
    });
});

// Base de datos
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

var app = builder.Build();

// Swagger
app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Endpoint de verificación
app.MapGet("/health", async (
    ApplicationDbContext context) =>
{
    var connected = await context.Database
        .CanConnectAsync();

    if (connected)
    {
        return Results.Ok(new
        {
            status = "Healthy",
            database = "Connected"
        });
    }

    return Results.StatusCode(503);
})
.WithTags("Health");

app.Run();