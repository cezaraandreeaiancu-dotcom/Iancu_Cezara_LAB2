using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Iancu_Cezara_LAB2.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthorization(options => 
{ 
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

// Add services to the container.

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Books");
    options.Conventions.AllowAnonymousToPage("/Books/Index");
    options.Conventions.AllowAnonymousToPage("/Books/Details");
    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");
});

// contextul principal
builder.Services.AddDbContext<Iancu_Cezara_LAB2Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Iancu_Cezara_LAB2Context")
        ?? throw new InvalidOperationException("Connection string 'Iancu_Cezara_LAB2Context' not found.")
    )
);

// contextul pentru Identity
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Iancu_Cezara_LAB2Context")
        ?? throw new InvalidOperationException("Connection string 'Iancu_Cezara_LAB2Context' not found.")
    )
);

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
options.SignIn.RequireConfirmedAccount = true)
 .AddRoles<IdentityRole>()
 .AddEntityFrameworkStores<LibraryIdentityContext>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// pentru autentificare și autorizare
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
