using Text_To_Image.Interface;
using Text_To_Image.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IDropdownService, DropdownService>();
builder.Services.AddTransient<IGeneratedImageService, GeneratedImageService>();
builder.Services.AddControllersWithViews();


#region Session Service
builder.Services.AddMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
#endregion

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}");

app.Run();
