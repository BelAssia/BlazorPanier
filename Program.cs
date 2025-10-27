using BlazorPanier.Components;
using BlazorPanier.Services;
using BlazorPanier.ViewModels;
using BlazorPanier.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration de la base de données
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=blazorpanierdb;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<BlazorPanierContext>(options =>
    options.UseSqlServer(connectionString));

// Enregistrement des services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Injection des services métier
builder.Services.AddScoped<ProduitService>();
builder.Services.AddScoped<ProduitViewModel>();
builder.Services.AddScoped<PanierService>();
builder.Services.AddScoped<PanierViewModel>();

var app = builder.Build();

// Configuration du pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Configuration des composants Blazor
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

// Création de la base de données si elle n'existe pas
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlazorPanierContext>();
    db.Database.EnsureCreated();
}

app.Run();
