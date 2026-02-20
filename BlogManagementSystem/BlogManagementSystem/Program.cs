using Blog_Management_System.Repository;
using Blog_Management_System.Repository.Interfaces;
using Blog_Management_System.Services;
using Blog_Management_System.Services.Interfaces;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services;
using BlogManagementSystem.Services.Interfaces;
using Ganss.Xss;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region "EF CORE Registration"
builder.Services.AddDbContext<BlogManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, Role>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
})
.AddEntityFrameworkStores<BlogManagementDbContext>()
.AddRoles<Role>()
.AddDefaultTokenProviders();
#endregion

#region "Service Registration"
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<IAdminService,  AdminService>();
builder.Services.AddScoped<IContentService, ContentService>();
builder.Services.AddControllersWithViews();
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
builder.Services.AddSingleton<IHtmlSanitizer, HtmlSanitizer>();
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
    app.UseExceptionHandler("/Auth/Register");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Register}/{id?}");

app.MapControllerRoute(
    name: "Home",
    pattern: "{controller=Blog}/{action=Index}/{id?}");

//app.MapControllerRoute(
//    name: "Form",
//    pattern: "{controller=Blog}/{action=Create}/{id?}");

//app.MapControllerRoute(
//    name: "Details",
//    pattern: "{controller=Blog}/{action=Details}/{id?}");

#endregion

app.Run();
