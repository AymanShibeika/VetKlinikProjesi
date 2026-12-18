using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Mcp;
using VetKlinik.Models;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(alan => $"{alan} sayı olmalıdır.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"'{deger}' {alan} için geçerli değil.");
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Ödev B: ASP.NET Core Identity, şifre kuralları "sau" kabul edilecek şekilde gevşetildi
builder.Services.AddIdentity<Kullanici, IdentityRole>(options =>
{
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddScoped<RandevuServisi>();
builder.Services.AddScoped<AsiServisi>();
builder.Services.AddScoped<RaporServisi>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/YetkisizErisim";

    // Ödev 5: API isteklerinde giriş sayfasına yönlendirme yerine 401/403 dönülür
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = 401;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = 403;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

// Ödev 6: MCP sunucusu, kişisel token ile korunur
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpTokenHandler>("McpToken", null);
builder.Services.AddAuthorization(o => o.AddPolicy("Mcp",
    p => p.AddAuthenticationSchemes("McpToken").RequireAuthenticatedUser()));
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .AddAuthorizationFilters()
    .WithTools<VetKlinikAraclari>(new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        // Türkçe karakterler \u015F gibi kaçış dizisine çevrilmesin
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver()
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await SeedData.Baslat(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Ondalık sayılar Türkçe (virgül) okunsun, UseRouting'den önce olmalı
var trKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trKultur),
    SupportedCultures = new List<CultureInfo> { trKultur },
    SupportedUICultures = new List<CultureInfo> { trKultur }
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapMcp("/mcp").RequireAuthorization("Mcp");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
