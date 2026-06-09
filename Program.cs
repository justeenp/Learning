using Microsoft.AspNetCore.Identity;
using PetShopProj.Configuration;
using PetShopProj.Data;
using PetShopProj.Hubs;
using Serilog;

/// <summary>
/// Program: The entry point of the PetShop web application.
/// Sets up the WebApplicationBuilder, registers dependencies via installers,
/// initializes the database schema/seeding, and configures the HTTP request pipeline middleware.
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for structured logging based on configuration settings.
builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));

// Scan and run all service installers implemented in the assembly to configure dependency injection.
builder.Services.InstallerServices(
    builder.Configuration,
    typeof(IServiceInstaller).Assembly);

var app = builder.Build();

// Create a scope to resolve services for database initialization and seeding.
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<PetDbContext>();
    var userMngr = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleMngr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Ensure database is created based on Ef Core model schema
    ctx.Database.EnsureCreated();

    // Create the default "Admin" role if it does not exist
    var adminRole = new IdentityRole("Admin");
    if (!ctx.Roles.Any())
    {
        roleMngr.CreateAsync(adminRole).GetAwaiter().GetResult();
    }

    // Create the default Admin user and associate it with the Admin role if not already present
    if (!ctx.Users.Any(u => u.UserName == "Admin"))
    {
        var adminUser = new IdentityUser
        {
            UserName = "Admin",
            Email = "admin@test.com",
        };
        var result = userMngr.CreateAsync(adminUser, "123456aA").GetAwaiter().GetResult();
        userMngr.AddToRoleAsync(adminUser, adminRole.Name).GetAwaiter().GetResult();
    }
}

{
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else
    {
        // Custom error handling path and HTTP Strict Transport Security (HSTS) settings for production.
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
}

// Enable session state for users
app.UseSession();

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Serve static assets from wwwroot folder
app.UseStaticFiles();

// Apply cookie policy requirements (e.g. GDPR consent)
app.UseCookiePolicy();

// Authenticate user requests
app.UseAuthentication();

// Map route handlers
app.UseRouting();

// Authorize user roles/permissions
app.UseAuthorization();

// Allow cross-origin requests (CORS) from any origin, method, or header to support external API queries
app.UseCors(builder => 
{
    builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
});

// Configure endpoint mappings
app.UseEndpoints(endpoints =>
{
    // Map SignalR Hub for call center notifications
    endpoints.MapHub<CallCenterHub>("/callcenter");
    
    // Map default MVC controller route pattern
    endpoints.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{Action=Index}/{id?}");

});

// Run the web application
app.Run();