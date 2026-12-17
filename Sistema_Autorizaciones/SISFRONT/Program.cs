using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.HttpOverrides;
using SISFRONT.Services.Publicidad;
using MudBlazor.Services;
using SISFRONT.Components;
using SISFRONT.Service;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddHttpContextAccessor(); // Importante para acceder al HttpContext
//builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddAppServices(); //Todos los servicios

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddHttpClient();


// Cliente HTTP para autenticación mediante SISLICBACK activo
builder.Services.AddHttpClient("SISLICBACK", client =>
{
    var variableActivo = builder.Configuration[
        "ApiSettings:VariableActivo"];

    if (string.IsNullOrWhiteSpace(variableActivo))
    {
        throw new InvalidOperationException(
            "No se configuró la variable activa de SISLICBACK.");
    }

    var url = builder.Configuration[
        $"ApiSettings:{variableActivo}"];

    if (string.IsNullOrWhiteSpace(url) ||
        !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttp &&
         uri.Scheme != Uri.UriSchemeHttps))
    {
        throw new InvalidOperationException(
            $"La URL configurada para {variableActivo} no es válida.");
    }

    client.BaseAddress = uri;
    client.Timeout = TimeSpan.FromSeconds(30);
});




builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/";
        options.Cookie.Name = "SISFRONT.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "SISFRONT.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.IdleTimeout = TimeSpan.FromHours(8);
});


builder.Services.AddHttpClient<IPublicidadApiService, PublicidadApiService>(
    client =>
    {
        var variableActivo = builder.Configuration[
            "ApiSettings:VariableActivo"];

        if (string.IsNullOrWhiteSpace(variableActivo))
        {
            throw new InvalidOperationException(
                "No se configuró la variable activa de SISLICBACK.");
        }

        var url = builder.Configuration[
            $"ApiSettings:{variableActivo}"];

        if (string.IsNullOrWhiteSpace(url) ||
    !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
    (uri.Scheme != Uri.UriSchemeHttp &&
     uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                $"La URL configurada para {variableActivo} no es válida.");
        }

        client.BaseAddress = uri;
        client.Timeout = TimeSpan.FromSeconds(30);
    });

builder.Services.AddControllersWithViews();
var app = builder.Build();


// Configure the HTTP request pipeline.
if(!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
