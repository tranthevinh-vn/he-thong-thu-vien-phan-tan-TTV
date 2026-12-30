using Library.Client.Web.Hubs;
using Library.Client.Web.Middleware;
using Library.Client.Web.Services;
using Library.Contracts.Options;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.ResponseCompression;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
var publicPageCacheSeconds = Math.Clamp(
    builder.Configuration.GetValue("OutputCache:PublicPageSeconds", 30),
    1,
    300);
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(
        PublicPageOutputCachePolicy.PolicyName,
        new PublicPageOutputCachePolicy(TimeSpan.FromSeconds(publicPageCacheSeconds)));
});
builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });
builder.Services.AddAuthorization();

var apiBaseUrl = builder.Configuration["LibraryApi:BaseUrl"] ?? "http://localhost:8080";
builder.Services.AddTransient<CorrelationIdHandler>();
builder.Services.AddTransient<ApiKeyHandler>();
builder.Services.AddHttpClient<LibraryApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
})
.AddHttpMessageHandler<CorrelationIdHandler>()
.AddHttpMessageHandler<ApiKeyHandler>()
.AddResilienceHandler("library-api", pipeline =>
{
    // Không retry để tránh tạo đơn đặt mượn trùng; chỉ giới hạn thời gian chờ.
    pipeline.AddTimeout(TimeSpan.FromSeconds(30));
});
builder.Services.Configure<RedisOptions>(builder.Configuration.GetSection("Redis"));
builder.Services.Configure<RateLimitOptions>(builder.Configuration.GetSection("RateLimit"));
builder.Services.Configure<LibraryInfoOptions>(builder.Configuration.GetSection("LibraryInfo"));
builder.Services.Configure<UploadMaintenanceOptions>(builder.Configuration.GetSection("UploadMaintenance"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IClientRateLimiter, ClientRateLimiter>();
builder.Services.AddHostedService<ReservationMonitorService>();
builder.Services.AddHostedService<OrphanCoverCleanupService>();

var app = builder.Build();

//app.UseMiddleware<SecurityHeadersMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseResponseCompression();
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/images") || context.Request.Path.StartsWithSegments("/previews"))
    {
        context.Response.OnStarting(() =>
        {
            if (context.Response.StatusCode == StatusCodes.Status200OK)
            {
                context.Response.Headers.CacheControl = "public, max-age=604800";
            }

            return Task.CompletedTask;
        });
    }

    await next();
});
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();
app.UseStatusCodePagesWithReExecute("/Home/ErrorStatus", "?code={0}");

app.MapStaticAssets();

app.MapHub<NotificationHub>("/hubs/notifications");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
