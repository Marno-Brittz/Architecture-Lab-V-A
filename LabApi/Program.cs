using Microsoft.EntityFrameworkCore;
using LabApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var folder = "Database";
var path = Path.Combine(Directory.GetCurrentDirectory(), folder);
var dbPath = Path.Combine(path, "LicenseItems.db");

builder.Services.AddDbContext<LicenseContext>(options => options.UseSqlite($"Data Source={dbPath}"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();