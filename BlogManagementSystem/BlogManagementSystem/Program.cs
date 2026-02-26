using Blog_Management_System.Repository;
using Blog_Management_System.Repository.Interfaces;
using Blog_Management_System.Services;
using Blog_Management_System.Services.Interfaces;
using BlogManagementSystem.CustomFilters;
using BlogManagementSystem.Data;
using BlogManagementSystem.Helpers;
using BlogManagementSystem.Middleware;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services;
using BlogManagementSystem.Services.Interfaces;
using Ganss.Xss;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region "EF CORE Registration"
builder.Services.AddDbContext<BlogManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();

builder.Services.AddIdentity<User, Role>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddEntityFrameworkStores<BlogManagementDbContext>()
.AddRoles<Role>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
});

#endregion

#region "Service Registration"
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IContentService, ContentService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IHtmlSanitizer, HtmlSanitizer>();
builder.Services.AddScoped<Sanitizer>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<LoggerFilter>();
});
#endregion

#region "Repository Registration"
builder.Services.AddScoped<IContentRepository, ContentRepository>();
#endregion

#region "Services"
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Blog Management API",
        Version = "v1"
    });
});

#endregion

var app = builder.Build();

#region "HTTP Pipeline"

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<BlogManagementDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blog API V1");
    });
}
else
{
    app.UseExceptionHandler("/Auth/Login");
    app.UseHsts();
}
app.UseMiddleware<CustomRoutingSplit>();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Dashboard}/{id?}");
//app.MapControllerRoute(
//    name: "Home",
//        pattern: "{controller=Blog}/{action=Index}/{id?}");

#endregion

app.Run();
