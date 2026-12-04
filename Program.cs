using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<JukeboxContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("JukeboxContext")));

var app = builder.Build();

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


app.Run();





// # Installeer de Mssql server van Microsoft
// # Maak een database aan in de Mssql server
// # Installeer de Visual Studio plugin voor de Mssql server
// # Maak een connectie met de MSSQL server in Visual Studio Code
// # Maak de migration voor de Genre table
// # Pas de migration toe op de database