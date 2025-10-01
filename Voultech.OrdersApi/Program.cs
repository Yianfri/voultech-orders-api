using Microsoft.EntityFrameworkCore;
using Voultech.OrdersApi.Infrastructure.Data;
using Voultech.OrdersApi.Services;
using System.Text.Json.Serialization;
using Voultech.OrdersApi.Infrastructure.Middleware;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        opts.JsonSerializerOptions.PropertyNamingPolicy = null;
    });


// conexión
var conn = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(conn))
    throw new InvalidOperationException("La cadena de conexión 'Default' no está configurada.");

// EF Core con LocalDB
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(conn));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Servicios de negocio
builder.Services.AddScoped<IOrderPricingService, OrderPricingService>();
builder.Services.AddScoped<IOrdenService, OrdenService>();
builder.Services.AddScoped<IProductoService, ProductoService>();

// Formato de los errores
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
            );

        var result = new
        {
            status = 400,
            title = "Bad Request",
            errors
        };

        return new BadRequestObjectResult(result);
    };
});

var app = builder.Build();

app.UseExceptionHandling();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () =>
    Results.Content(@"
        <html>
          <head>
            <meta charset='UTF-8'>
            <title>Voultech Orders API</title>
            <style>
              body {
                font-family: Arial, sans-serif;
                text-align: center;
                background-color: #1e1e1e;
                color: #f1f1f1;
                margin: 0;
                padding: 0;
              }
              header {
                background-color: #000;
                padding: 15px;
              }
              header h1 {
                color: #F28C28; /* Naranjo Voultech */
                margin: 0;
              }
              .container {
                padding: 50px;
              }
              a {
                display: inline-block;
                margin-top: 20px;
                padding: 12px 24px;
                background: #F28C28;
                color: white;
                text-decoration: none;
                border-radius: 6px;
                font-weight: bold;
              }
              a:hover {
                background: #d97706;
              }
            </style>
          </head>
          <body>
            <header>
              <h1>🚀 Voultech Orders API</h1>
            </header>
            <div class='container'>
              <p>Bienvenido a la API de gestión de <b>Órdenes</b> y <b>Productos</b>.</p>
              <p>Puedes explorar y probar los endpoints en la documentación Swagger:</p>
              <a href='/swagger'>Ir a Swagger</a>
            </div>
          </body>
        </html>",
        "text/html")).ExcludeFromDescription();

app.Run();