using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("BibliotecaContext") ?? throw new InvalidOperationException("Connection string 'BibliotecaContext' not found.");

builder.Services.AddDbContext<BibliotecaContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
   .AddEntityFrameworkStores<BibliotecaContext>();

// Add services to the container.
builder.Services.AddControllersWithViews( options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
}
);

builder.Services.AddRazorPages( options =>
{
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Login");
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Register");
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Logout");
    options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/AccessDenied");
}

);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Bibliotecario", "Estudiante" };

    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
            await roleManager.CreateAsync(new IdentityRole(rol));
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    var bibliotecario = await userManager.FindByEmailAsync("bibliotecario@hbtechworks.com");
    if (bibliotecario == null)
    {
        bibliotecario = new ApplicationUser { UserName = "bibliotecario@hbtechworks.com", Email = "bibliotecario@hbtechworks.com", EmailConfirmed = true };
        await userManager.CreateAsync(bibliotecario, "Biblio123!");
        //await userManager.AddToRoleAsync(bibliotecario, "Bibliotecario"); 
    }
    if (!await userManager.IsInRoleAsync(bibliotecario, "Bibliotecario"))
        await userManager.AddToRoleAsync(bibliotecario, "Bibliotecario");


        var usuario1 = await userManager.FindByEmailAsync("hbborja99@gmail.com");
    if (usuario1 == null)
    {
        usuario1 = new ApplicationUser { UserName = "hbborja99@gmail.com", Email = "hbborja99@gmail.com", EmailConfirmed = true };
        await userManager.CreateAsync(usuario1, "Usuario123!");
        await userManager.AddToRoleAsync(usuario1, "Estudiante");
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages();

app.Run();
