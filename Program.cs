using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;
using SmartLink.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<UrlService>(); // 👈 Add this

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// ✅ Fixed endpoint
app.MapGet("/{id}", (string id, HttpContext context, [FromServices] UrlService service) =>
{
    var url = service.Get(id);
    if (url == null)
        return Results.NotFound("Link expired or invalid.");

    var referrer = context.Request.Headers.Referer.ToString() ?? "direct";
    service.RecordClick(id, referrer);

    return Results.Redirect(url.OriginalUrl);
});

app.Run();