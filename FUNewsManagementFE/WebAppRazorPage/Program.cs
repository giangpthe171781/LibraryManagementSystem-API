using System.Diagnostics;
using System;
using WebAppRazorPage.Middleware;

var builder = WebApplication.CreateBuilder(args);
string url = "https://localhost:7285";
builder.WebHost.UseUrls(url);

// ⚠ TỰ ĐỘNG MỞ TRÌNH DUYỆT
try
{
    Process.Start(new ProcessStartInfo
    {
        FileName = url,
        UseShellExecute = true
    });
}
catch { /* Bỏ qua nếu lỗi */ }

builder.Services.AddRazorPages();
builder.Services.AddHttpClient("MyApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/"); // API URL
});
builder.Services.AddHttpClient();

// Add HttpContextAccessor for JWT token service
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Use JWT Authorization Middleware instead of Cookie Authentication
app.UseJwtAuthorization();

app.MapRazorPages();

app.Run();
