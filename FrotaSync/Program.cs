using FrotaSync.Data;
using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Conexão com SQL Server
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Configuração do Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // E-mail
    options.User.RequireUniqueEmail = true;

    // Senhas
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    // Bloqueio após tentativas incorretas
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. Serviços da aplicação
builder.Services.AddRazorPages();

builder.Services.AddScoped<FrotaService>();
builder.Services.AddScoped<IdentityInitializer>();

var app = builder.Build();

// 4. Criar as funções do Identity, caso não existam
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider
        .GetRequiredService<IdentityInitializer>();

    await initializer.InitializeAsync();
}

// 5. Configurações do ambiente
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 6. Autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();