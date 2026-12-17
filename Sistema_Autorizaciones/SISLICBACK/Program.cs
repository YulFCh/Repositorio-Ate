using Microsoft.AspNetCore.HttpOverrides;
using QuestPDF.Infrastructure;
using SISLICBACK.Services;
using SISLICBACK.Services.Publicidad;
using SISLICBACK.Services.Publicidad.Certificado;
using SISLICBACK.Services.Publicidad.Resolucion;
using SISLICBACK.Services.Publicidad.Solicitud;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);

// --- PASO 1: Definir una política de CORS ---
var misOrigenesPermitidos = "_misOrigenesPermitidos";

builder.Services.AddCors(options => {
    options.AddPolicy(name: misOrigenesPermitidos,
                      policy => {
                          // Reemplaza con la URL de tu Angular (ej. http://localhost:4200)
                          policy.AllowAnyOrigin()
                          //.WithOrigins("http://localhost:4200")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
// -------------------------------------------

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddControllers();

builder.Services.AddAuthorization();


builder.Services.AddEndpointsApiExplorer();
ServiceMain.RegisterServices(builder.Services);
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();// para la consulta PIDE

builder.Services.AddScoped<PersoAsocService>();
builder.Services.AddScoped<PuntoUbicacionService>();
builder.Services.AddScoped<ConsultaSolcitudesService>();
// Publicidad
builder.Services.AddHttpClient<PersonaService>();
builder.Services.AddScoped<CatalogosService>();
builder.Services.AddScoped<SolicitudPubService>();
builder.Services.AddScoped<ResolucionPubService>();
builder.Services.AddScoped<CertificadoPubService>();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions {
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    ForwardLimit = 1
});

app.UseSwagger();
app.UseSwaggerUI();

//app.UseHttpsRedirection();

// --- PASO 2: Activar CORS ---
// IMPORTANTE: Debe ir ANTES de UseAuthorization y DESPUÉS de HttpsRedirection
app.UseCors(misOrigenesPermitidos);
// ----------------------------

app.UseAuthorization();

app.MapControllers();

app.Run();