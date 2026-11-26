using System.Reflection;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ParcelTracker REST API",
        Version = "v1",
        Description = "API для обліку, створення та відстеження поштових відправлень."
    });

    string xmlName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    string xmlFullPath = Path.Combine(AppContext.BaseDirectory, xmlName);
    if (File.Exists(xmlFullPath))
    {
        c.IncludeXmlComments(xmlFullPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ParcelTracker API v1");
    c.RoutePrefix = "swagger";
});

app.MapControllers();
app.Run();
