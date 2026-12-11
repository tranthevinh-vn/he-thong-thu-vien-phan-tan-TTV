using Library.Client.Web.Hubs;
using Library.Client.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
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
builder.Services.AddHostedService<ReservationMonitorService>();

var app = builder.Build();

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

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseStatusCodePagesWithReExecute("/Home/ErrorStatus", "?code={0}");

app.MapStaticAssets();

app.MapHub<NotificationHub>("/hubs/notifications");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
