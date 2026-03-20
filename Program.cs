using Application.Interfaces;
using Infrastructure.Extractors;
using Microsoft.Extensions.Http;

var builder = Host.CreateApplicationBuilder(args);

// Configuración
builder.Services.AddHttpClient();

// Registrar extractores
builder.Services.AddTransient<IExtractor, CsvExtractor>();
builder.Services.AddTransient<IExtractor, DatabaseExtractor>();
builder.Services.AddTransient<IExtractor, ApiExtractor>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();