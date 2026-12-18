using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using ProyectoLibreria.Services;
using ProyectoLibreria.Data;

var builder = WebApplication.CreateBuilder(args);

// Protege automáticamente las solicitudes POST/PUT/PATCH/DELETE de MVC contra CSRF.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Nunca almacenar la contraseña de MySQL en appsettings.json ni en Git.
// Definir ConnectionStrings:DefaultConnection en User Secrets o en una variable de entorno.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Falta la conexión MySQL. Configura ConnectionStrings:DefaultConnection " +
        "mediante User Secrets (Visual Studio > Administrar secretos de usuario). " +
        "Consulta INSTRUCCIONES.md.");
}

builder.Services.AddDbContext<AplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<CatalogoInteligenteService>();
builder.Services.AddScoped<RecomendacionesLectorService>();
builder.Services.AddScoped<AvisosService>();
builder.Services.AddScoped<AsistenteGuiadoService>();
builder.Services.AddHttpClient<GeminiAsistenteService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(25);
});

// Limitar las consultas externas de Watson, incluso si la clave es expuesta.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("watson-catalogo", limiter =>
    {
        limiter.PermitLimit = 120;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
    options.AddFixedWindowLimiter("gemini-chat", limiter =>
    {
        limiter.PermitLimit = 20;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
});
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
// Los endpoints /api/watson/catalogo usan rutas por atributos.
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
