using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Authorization;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Middleware;
using QRFastSlipsUI.Services;

namespace QRFastSlipsUI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            // --- MVC + global [Authorize] (tüm sayfalar login ister, aksi belirtilmedikçe) ---
            builder.Services.AddControllersWithViews(options =>
            {
                AuthorizationPolicy policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                options.Filters.Add(new AuthorizeFilter(policy));
            });
            // --- Antiforgery: QrSlip sayfasýndaki fetch isteðinin gönderdiði header adýný açýkça eþleþtir ---
            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "RequestVerificationToken";
            });
            // --- Cookie Authentication ---
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.HttpOnly = true;
                });
            // --- Data Protection: anahtarlar dosya yerine DB'de saklanýyor ---
            string dataProtectionAppName = builder.Configuration["DataProtection:ApplicationName"]
                ?? "QRFastSlipsProject";
            string connectionString = builder.Configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Connection string 'Default' bulunamadý.");
            builder.Services.AddDataProtection()
                .SetApplicationName(dataProtectionAppName);
            builder.Services.Configure<KeyManagementOptions>(options =>
            {
                options.XmlRepository = new DapperXmlKeyRepository(connectionString);
            });
            // --- Dapper baðlantý fabrikasý ---
            builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            // --- Repository'ler ---
            builder.Services.AddScoped<IBulutErpSettingsRepository, BulutErpSettingsRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IProductionSlipLogRepository, ProductionSlipLogRepository>();
            // --- Servisler ---
            builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
            builder.Services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
            builder.Services.AddScoped<IFastProdSlipService, FastProdSlipService>();
            builder.Services.AddScoped<IBulutErpConnectionService, BulutErpConnectionService>();
            // --- HTTP Client'lar (Logo entegrasyonu) ---
            builder.Services.AddHttpClient("BulutErpIdm", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            builder.Services.AddHttpClient("BulutErpApi", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            WebApplication app = builder.Build();
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });
            // NOT: Taný kodu aktifken aþaðýdaki UseExceptionHandler bloðu
            // devre dýþý býrakýldý ki UseDeveloperExceptionPage devreye girsin.
            // if (!app.Environment.IsDevelopment())
            // {
            //     app.UseExceptionHandler("/Home/Error");
            //     app.UseHsts();
            // }
            app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseMiddleware<ActiveUserCheckMiddleware>();
            app.UseAuthorization();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.Run();
        }
    }
}