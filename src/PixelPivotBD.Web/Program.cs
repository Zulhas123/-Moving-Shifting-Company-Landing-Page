using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Net.Http.Headers;
using PixelPivotBD.Application;
using PixelPivotBD.Infrastructure;
using PixelPivotBD.Infrastructure.Data;
using PixelPivotBD.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------- Layers

builder.Services.AddInfrastructureLayer(builder.Configuration);
builder.Services.AddApplicationLayer();

// ---------------------------------------------------------------- MVC

builder.Services.AddControllersWithViews(options =>
{
    // Every non-GET request must carry a valid anti-forgery token.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.Add(new ResponseCacheAttribute { NoStore = true, Location = ResponseCacheLocation.None });
})
.AddRazorRuntimeCompilation();

builder.Services.AddMemoryCache(options => options.SizeLimit = 512);
builder.Services.AddHttpContextAccessor();
builder.Services.AddResponseCaching();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";

    // A "__Host-" prefix would be stronger, but browsers reject that prefix on any cookie
    // not marked Secure — which silently breaks every form when the site is served over
    // plain HTTP (local development, or behind a TLS-terminating proxy on http://).
    options.Cookie.Name = "ppbd-csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.LogoutPath = "/account/logout";
    options.AccessDeniedPath = "/account/access-denied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.Name = "ppbd-auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "ppbd-session";
});

// Brotli/Gzip on text responses is one of the cheapest Core Web Vitals wins available.
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
    {
        "image/svg+xml", "application/json", "application/manifest+json"
    });
});

builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Optimal);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Optimal);

// Honour X-Forwarded-* so HTTPS redirects and client IPs are correct behind nginx/Docker.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // Cleared because the proxy address is not known at build time (Docker, nginx, a cloud
    // load balancer). Restrict these to your actual proxy range in a hardened deployment.
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
    options.Preload = true;
});

// Backs the container HEALTHCHECK and any load-balancer probe.
builder.Services.AddHealthChecks()
    .AddDbContextCheck<PixelPivotBD.Infrastructure.Data.ApplicationDbContext>(
        name: "database",
        tags: new[] { "ready" });

var app = builder.Build();

// ---------------------------------------------------------------- Pipeline

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error/500");
    app.UseHsts();
}

// Persists unhandled exceptions to the admin error log, then re-throws to the handler above.
app.UseMiddleware<ErrorLoggingMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseHttpsRedirection();
app.UseResponseCompression();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Static assets are content-hashed via ?v= in the views, so a long max-age is safe.
        var maxAge = app.Environment.IsDevelopment() ? TimeSpan.FromMinutes(1) : TimeSpan.FromDays(365);

        ctx.Context.Response.GetTypedHeaders().CacheControl = new CacheControlHeaderValue
        {
            Public = true,
            MaxAge = maxAge
        };
    }
});

app.UseRouting();
app.UseResponseCaching();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Records a page view for every successful public GET.
app.UseMiddleware<AnalyticsMiddleware>();

// ---------------------------------------------------------------- Routes

// Liveness: the process is up. Deliberately does not touch the database, so a database
// outage does not cause the orchestrator to kill an otherwise healthy container.
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false
});

// Readiness: the process is up *and* the database is reachable.
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "blog-detail",
    pattern: "blog/{slug}",
    defaults: new { controller = "Blog", action = "Details" });

app.MapControllerRoute(
    name: "service-detail",
    pattern: "services/{slug}",
    defaults: new { controller = "Home", action = "ServiceDetails" });

app.MapControllerRoute(
    name: "portfolio-detail",
    pattern: "portfolio/{slug}",
    defaults: new { controller = "Home", action = "PortfolioDetails" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ---------------------------------------------------------------- Startup migration + seed

if (builder.Configuration.GetValue("Database:AutoMigrateOnStartup", true))
{
    try
    {
        await DbSeeder.SeedAsync(app.Services);
    }
    catch (Exception ex)
    {
        // The site should still start so the operator can reach the error page and fix the
        // connection string, rather than crash-looping in a container.
        app.Services.GetRequiredService<ILoggerFactory>()
           .CreateLogger("Startup")
           .LogCritical(ex, "Database migration or seeding failed. The application will start without seed data.");
    }
}

app.Run();
