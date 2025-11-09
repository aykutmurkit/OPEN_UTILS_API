using Microsoft.OpenApi.Models;
using openUTILS.Endpoints;
using openUTILS.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "openUTILS API",
        Version = "v1.0",
        Description = @"**openUTILS** - Unified API Gateway for Open-Source Utilities

This API provides a centralized access point to multiple open-source APIs, including:
- **Open-Meteo**: Weather data and forecasts
- **OpenStreetMap Nominatim**: Geocoding and reverse geocoding
- **OSRM**: Route planning and navigation

**Purpose**: This project aggregates various open-source APIs into a single, easy-to-use interface. 
It is provided as a free, non-commercial service with no revenue generation intent.

**License**: MIT License
**Developer**: Aykut Mürkit
**Source**: All underlying APIs are open-source and publicly available.",
        Contact = new OpenApiContact
        {
            Name = "Aykut Mürkit",
            Email = "aykutmurkit@example.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
});

builder.Services.AddHttpClient("open-meteo", client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/");
});

builder.Services.AddHttpClient("nominatim", client =>
{
    client.BaseAddress = new Uri("https://nominatim.openstreetmap.org/");
    client.DefaultRequestHeaders.Add("User-Agent", "openUTILS/1.0");
});

builder.Services.AddHttpClient("osrm", client =>
{
    client.BaseAddress = new Uri("https://router.project-osrm.org/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddScoped<IOpenMeteoService, OpenMeteoService>();
builder.Services.AddScoped<INominatimService, NominatimService>();
builder.Services.AddScoped<IOsrmService, OsrmService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapWeatherEndpoints();
app.MapNominatimEndpoints();
app.MapOsrmEndpoints();

app.Run();
